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
        public async Task<JsonResult> SendFeeReceiptEmail([FromBody] SendReceiptBO data, [FromServices] SchoolRepository schoolRepository)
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
            SchoolBO school = schoolRepository.GetSchoolOrEmpty();
            string html = ReceiptEmail.Build(
                school, student.StudentName, student.AdmissionNumber,
                string.Join("-", new[] { student.ClassName, student.SectionName }.Where(part => !string.IsNullOrWhiteSpace(part))),
                data.ReceiptNo, data.PaymentDate ?? DateTime.Today,
                data.Items?.Count > 0
                    ? data.Items.Select(item => (item.Name ?? "Fee", item.Amount))
                    : new[] { (feeName, data.Amount) },
                data.PaymentMode, data.TransactionNumber);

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

        [HttpPost("SendExamNotice")]
        [Authorize(Roles = "Admin")]
        public async Task<JsonResult> SendExamNotice([FromBody] ExamNoticeBO data)
        {
            string LoginID = HttpContext.User.Identity.Name;

            var classes = (data.ClassNames ?? new List<string>())
                .Select(c => (c ?? "").Trim().ToLower())
                .ToHashSet();

            var students = _studentRepo.GetStudentList()
                .Where(s => classes.Contains((s.ClassName ?? "").Trim().ToLower()))
                .ToList();

            var withEmail = students
                .Where(s => !string.IsNullOrWhiteSpace(s.ParentEmail) && s.ParentEmail.Contains("@"))
                .ToList();

            string examName = System.Net.WebUtility.HtmlEncode(data.ExamName ?? "Examination");
            string examType = System.Net.WebUtility.HtmlEncode(data.ExamType ?? "");
            string typeText = examType == "" ? "" : " (" + examType + ")";
            string start = data.StartDate.HasValue ? data.StartDate.Value.ToString("dd MMM yyyy") : "";
            string end = data.EndDate.HasValue ? data.EndDate.Value.ToString("dd MMM yyyy") : "";

            string when;
            if (start == "" && end == "") when = "The dates will be announced soon.";
            else if (start == end || end == "") when = "Date: <b>" + start + "</b>";
            else if (start == "") when = "Date: <b>" + end + "</b>";
            else when = "Dates: <b>" + start + "</b> to <b>" + end + "</b>";

            string marksText = data.MaxMarks.HasValue ? "<br/>Maximum marks: <b>" + data.MaxMarks + "</b>" : "";
            string subject = "Upcoming exam: " + (data.ExamName ?? "Examination");

            // send up to 5 emails at a time
            var gate = new SemaphoreSlim(5);
            var tasks = withEmail.Select(async s =>
            {
                await gate.WaitAsync();
                try
                {
                    string studentName = System.Net.WebUtility.HtmlEncode(s.StudentName ?? "your child");
                    string className = System.Net.WebUtility.HtmlEncode(s.ClassName ?? "");

                    string html =
                        "<p>Dear Parent,</p>" +
                        "<p>This is to inform you that the <b>" + examName + "</b>" + typeText +
                        " for <b>" + studentName + "</b> (Class " + className + ") has been scheduled.</p>" +
                        "<p>" + when + marksText + "</p>" +
                        "<p>Please make sure your child is well prepared and arrives on time.</p>" +
                        "<p>Thank you.</p>";

                    var r = await _email.SendAsync(s.ParentEmail, s.FatherGuardianName ?? "Parent", subject, html);
                    return new { Student = s, Result = r };
                }
                finally
                {
                    gate.Release();
                }
            }).ToList();

            var results = await Task.WhenAll(tasks);

            // log one row per email (one at a time, the database connection is shared)
            int sent = 0;
            int failed = 0;
            foreach (var item in results)
            {
                if (item.Result.Ok) sent++; else failed++;

                _repo.AddNotificationLog(new NotificationBO
                {
                    StudentId = item.Student.StudentId,
                    Channel = "Email",
                    NotificationType = "ExamNotice",
                    Recipient = item.Student.ParentEmail,
                    Status = item.Result.Ok ? "Sent" : "Failed",
                    ProviderMessageId = item.Result.MessageId,
                    ErrorMessage = item.Result.Error,
                    CreatedBy = LoginID
                });
            }

            return new JsonResult(new
            {
                result = new
                {
                    totalStudents = students.Count,
                    sent = sent,
                    failed = failed,
                    skippedNoEmail = students.Count - withEmail.Count
                }
            });
        }

        [HttpGet("GetNotificationLogList")]
        [Authorize(Roles = "Admin")]
        public JsonResult GetNotificationLogList(int? studentId)
        {
            return new JsonResult(new { result = _repo.GetNotificationLogList(studentId) });
        }
    }
}