using HSMS.API.BO;
using HSMS.API.Repository;
using HSMS.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace HSMS.API.Controllers
{
    // A parent pays fees online. The student always comes from the token.
    [Authorize(Roles = "Student")]
    [ApiController]
    [Route("api/[controller]")]
    public class OnlinePaymentController : ControllerBase
    {
        private readonly OnlinePaymentRepository _paymentRepository;
        private readonly StudentRepository _studentRepository;
        private readonly NotificationRepository _notificationRepository;
        private readonly SchoolRepository _schoolRepository;
        private readonly SchoolSettingRepository _settingRepository;
        private readonly RazorpayService _razorpay;
        private readonly BrevoEmailService _email;

        public OnlinePaymentController(
            OnlinePaymentRepository paymentRepository,
            StudentRepository studentRepository,
            NotificationRepository notificationRepository,
            SchoolRepository schoolRepository,
            SchoolSettingRepository settingRepository,
            RazorpayService razorpay,
            BrevoEmailService email)
        {
            _paymentRepository = paymentRepository;
            _studentRepository = studentRepository;
            _notificationRepository = notificationRepository;
            _schoolRepository = schoolRepository;
            _settingRepository = settingRepository;
            _razorpay = razorpay;
            _email = email;
        }

        // START PAYMENT - checks the amount and creates the Razorpay order for it
        [HttpPost]
        [Route("StartPayment")]
        public async Task<IActionResult> StartPayment(OnlinePaymentBO Data)
        {
            string LoginID = HttpContext.User.Identity!.Name!;

            if (!_razorpay.IsReady)
            {
                return BadRequest(new { message = "Online payment is not switched on yet. Please pay at the school office." });
            }

            var details = _studentRepository.GetMyDetails(LoginID);
            if (details == null) return NotFound(new { message = "This login is not linked to a student." });

            var open = FeeAllocator.GetOpenFees(details, DateTime.Today);
            int total = FeeAllocator.Total(open);

            if (Data.Amount <= 0 || Data.Amount > total)
            {
                return BadRequest(new { message = $"Enter an amount from Rs. 1 to Rs. {total}." });
            }

            int left = FeeAllocator.Allocate(open, Data.Amount).Left;
            if (left > 0)
            {
                return BadRequest(new { message = $"Pay the full Rs. {total}, or Rs. {Data.Amount - left} or less." });
            }

            try
            {
                string orderId = await _razorpay.CreateOrder(Data.Amount, LoginID);
                _paymentRepository.AddOnlinePayment(orderId, LoginID, Data.Amount);
                return Ok(new { result = new { orderId = orderId, keyId = _razorpay.KeyId, amount = Data.Amount * 100L } });
            }
            catch (Exception exception) when (exception is ApplicationException or HttpRequestException or TaskCanceledException)
            {
                Console.WriteLine($"Online payment could not start: {exception.Message}");
                return StatusCode(502, new { message = "The payment could not be started. Nothing was charged. Please try again." });
            }
        }

        // CONFIRM PAYMENTS - asks Razorpay about every payment this student has started and
        // records those that are paid. Also called when the page opens, so a payment is not
        // lost when the browser was closed too early
        [HttpPost]
        [Route("ConfirmPayments")]
        public async Task<IActionResult> ConfirmPayments()
        {
            string LoginID = HttpContext.User.Identity!.Name!;
            int recorded = 0;
            bool failed = false;

            if (!_razorpay.IsReady) return Ok(new { result = new { recorded = recorded, failed = failed } });

            foreach (OnlinePaymentBO payment in _paymentRepository.GetPendingOnlinePayments(LoginID))
            {
                try
                {
                    var settled = await _razorpay.GetSettledPayment(payment.OrderId!, payment.Amount);
                    if (settled == null) continue;

                    // worked out again: something may have been paid at the office in between
                    var details = _studentRepository.GetMyDetails(LoginID)!;
                    var parts = GetParts(details, payment.Amount);

                    string mode = ModeOf(settled.Value.Method);
                    var (saved, paymentIds) = _paymentRepository.ConfirmOnlinePayment(
                        payment.OrderId!, settled.Value.PaymentId, mode,
                        JsonSerializer.Serialize(parts, new JsonSerializerOptions(JsonSerializerDefaults.Web)));

                    recorded += saved;
                    if (saved > 0) await EmailReceipt(parts, paymentIds, mode, settled.Value.PaymentId, LoginID);
                }
                catch (Exception exception) when (exception is ApplicationException or HttpRequestException or TaskCanceledException)
                {
                    // it stays pending, so the next visit tries again
                    failed = true;
                    Console.WriteLine($"Online payment {payment.OrderId} was not recorded: {exception.Message}");
                }
            }

            return Ok(new { result = new { recorded = recorded, failed = failed } });
        }

        // The money is already paid, so every rupee must go somewhere, even if less is due now
        private static List<FeePart> GetParts(Dictionary<string, object?> details, int amount)
        {
            var (parts, left) = FeeAllocator.Allocate(FeeAllocator.GetOpenFees(details, DateTime.Today), amount);
            if (left <= 0) return parts;

            if (parts.Count > 0)
            {
                parts[^1].Amount += left;
                return parts;
            }

            var fee = ((List<Dictionary<string, object?>>)details["fees"]!).FirstOrDefault()
                ?? throw new ApplicationException("The student has no fee record.");
            var head = ((List<Dictionary<string, object?>>)details["structures"]!).FirstOrDefault();
            parts.Add(new FeePart
            {
                FeeId = Convert.ToInt32(fee["feeId"]),
                FeeHead = head?["feeHead"]?.ToString() ?? "School fee",
                Amount = left
            });
            return parts;
        }

        private static string ModeOf(string method) => method switch
        {
            "upi" => "UPI",
            "card" => "Card",
            "netbanking" => "Net Banking",
            _ => "Online"
        };

        // A failed email never undoes a payment
        private async Task EmailReceipt(
            List<FeePart> parts, List<int> paymentIds, string paymentMode, string paymentId, string loginID)
        {
            if (!_settingRepository.IsOn("ReceiptEmail")) return;

            int? studentId = null;
            string? email = null;
            try
            {
                // read again, so the balance on the receipt includes this payment
                var details = _studentRepository.GetMyDetails(loginID)!;
                var student = (Dictionary<string, object?>)details["student"]!;
                studentId = Convert.ToInt32(((List<Dictionary<string, object?>>)details["fees"]!)[0]["studentId"]);
                email = student["parentEmail"]?.ToString()?.Trim();
                if (string.IsNullOrWhiteSpace(email))
                {
                    LogReceipt(studentId, email, paymentId, null, "The student has no email address.", loginID);
                    return;
                }

                SchoolBO school = _schoolRepository.GetSchoolOrEmpty();
                string html = ReceiptEmail.Build(
                    school,
                    student["studentName"]?.ToString(),
                    student["admissionNumber"]?.ToString(),
                    string.Join("-", new[] { student["className"], student["sectionName"] }
                        .Select(part => part?.ToString()).Where(part => !string.IsNullOrWhiteSpace(part))),
                    paymentIds.Count > 0 ? ReceiptEmail.ReceiptNumber(paymentIds.Min()) : null,
                    DateTime.Now,
                    parts.Select(part => (part.FeeHead, (decimal)part.Amount)),
                    paymentMode,
                    paymentId,
                    FeeAllocator.Total(FeeAllocator.GetOpenFees(details, DateTime.Today)));

                var result = await _email.SendAsync(
                    email, student["fatherGuardianName"]?.ToString() ?? "Parent",
                    $"Fee receipt for {student["studentName"]} - {ReceiptEmail.SchoolName(school)}", html);

                LogReceipt(studentId, email, paymentId, result.MessageId, result.Ok ? null : result.Error, loginID);
            }
            catch (Exception exception)
            {
                LogReceipt(studentId, email, paymentId, null, exception.Message, loginID);
            }
        }

        // Every attempt is in the notification log, also one that never reached the email service
        private void LogReceipt(
            int? studentId, string? email, string paymentId, string? messageId, string? error, string loginID)
        {
            if (error != null) Console.WriteLine($"Receipt email for {paymentId} was not sent: {error}");
            try
            {
                _notificationRepository.AddNotificationLog(new NotificationBO
                {
                    StudentId = studentId,
                    Channel = "Email",
                    NotificationType = "FeeReceipt",
                    Recipient = string.IsNullOrWhiteSpace(email) ? "N/A" : email,
                    Status = error == null ? "Sent" : "Failed",
                    ProviderMessageId = messageId!,
                    ErrorMessage = (error?.Length > 900 ? error[..900] : error)!,
                    CreatedBy = loginID
                });
            }
            catch (Exception exception)
            {
                Console.WriteLine($"Receipt email for {paymentId} could not be logged: {exception.Message}");
            }
        }
    }
}
