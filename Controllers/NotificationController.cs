using HSMS.API.BO;
using HSMS.API.Repository;
using HSMS.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HSMS.API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class NotificationController : ControllerBase
    {
        private readonly NotificationRepository _repo;
        private readonly StudentRepository _studentRepo;
        private readonly TwilioWhatsAppService _whatsApp;
        private readonly BrevoEmailService _email;

        public NotificationController(
            NotificationRepository repo,
            StudentRepository studentRepo,
            TwilioWhatsAppService whatsApp,
            BrevoEmailService email)
        {
            _repo = repo;
            _studentRepo = studentRepo;
            _whatsApp = whatsApp;
            _email = email;
        }

        [HttpPost("SendFeeReceiptEmail")]
        [Authorize(Roles = "Admin")]
        public async Task<JsonResult> SendFeeReceiptEmail([FromBody] SendReceiptBO data)
        {
            string LoginID = HttpContext.User.Identity.Name;

            var student = _studentRepo.GetStudentList()
                .FirstOrDefault(s => s.StudentId == data.StudentId);

            if (student == null || string.IsNullOrWhiteSpace(student.ParentEmail))
            {
                _repo.AddNotificationLog(new NotificationBO
                {
                    StudentId = data.StudentId,
                    Channel = "Email",
                    NotificationType = "FeeReceipt",
                    Recipient = "N/A",
                    Status = "Failed",
                    ErrorMessage = "Student or parent email not found.",
                    CreatedBy = LoginID
                });
                return new JsonResult(new { result = new { sent = false, messageId = (string?)null, error = "Parent email not found." } });
            }

            string feeName = data.FeeName ?? "school fees";
            string html =
                $"<p>Dear Parent,</p>" +
                $"<p>We have received a payment of <b>Rs. {data.Amount:N2}</b> towards <b>{feeName}</b> " +
                $"for <b>{student.StudentName}</b>.</p>" +
                $"<p>Receipt No: <b>{data.ReceiptNo}</b><br/>Date: {DateTime.Now:dd MMM yyyy}</p>" +
                $"<p>Thank you.</p>";

            var result = await _email.SendAsync(
                student.ParentEmail, student.FatherGuardianName ?? "Parent",
                $"Fee receipt {data.ReceiptNo} - {student.StudentName}", html);

            _repo.AddNotificationLog(new NotificationBO
            {
                StudentId = data.StudentId,
                Channel = "Email",
                NotificationType = "FeeReceipt",
                Recipient = student.ParentEmail,
                Status = result.Ok ? "Sent" : "Failed",
                ProviderMessageId = result.MessageId,
                ErrorMessage = result.Error,
                CreatedBy = LoginID
            });

            return new JsonResult(new { result = new { sent = result.Ok, messageId = result.MessageId, error = result.Error } });
        }

        [HttpPost("SendFeeReceipt")]
        [Authorize(Roles = "Admin")]
        public async Task<JsonResult> SendFeeReceipt([FromBody] SendReceiptBO data)
        {
            string LoginID = HttpContext.User.Identity.Name;

            var student = _studentRepo.GetStudentList()
                .FirstOrDefault(s => s.StudentId == data.StudentId);

            if (student == null || string.IsNullOrWhiteSpace(student.ParentContact))
            {
                _repo.AddNotificationLog(new NotificationBO
                {
                    StudentId = data.StudentId,
                    Channel = "WhatsApp",
                    NotificationType = "FeeReceipt",
                    Recipient = "N/A",
                    Status = "Failed",
                    ErrorMessage = "Student or parent contact number not found.",
                    CreatedBy = LoginID
                });
                return new JsonResult(new { result = new { sent = false, messageId = (string?)null, error = "Parent contact number not found." } });
            }

            string message =
                $"Dear Parent, we have received Rs. {data.Amount:N2} towards {data.FeeName ?? "school fees"} " +
                $"for {student.StudentName}. Receipt No: {data.ReceiptNo}. Thank you.";

            var result = await _whatsApp.SendTextAsync(
                student.ParentContact,
                message,
                $"Rs. {data.Amount:N0} for {data.FeeName ?? "fees"}",
                $"receipt {data.ReceiptNo}");

            _repo.AddNotificationLog(new NotificationBO
            {
                StudentId = data.StudentId,
                Channel = "WhatsApp",
                NotificationType = "FeeReceipt",
                Recipient = TwilioWhatsAppService.NormalizePhone(student.ParentContact),
                Status = result.Ok ? "Sent" : "Failed",
                ProviderMessageId = result.MessageId,
                ErrorMessage = result.Error,
                CreatedBy = LoginID
            });

            return new JsonResult(new { result = new { sent = result.Ok, messageId = result.MessageId, error = result.Error } });
        }

        [HttpGet("GetNotificationLogList")]
        [Authorize(Roles = "Admin")]
        public JsonResult GetNotificationLogList(int? studentId)
        {
            return new JsonResult(new { result = _repo.GetNotificationLogList(studentId) });
        }
    }
}