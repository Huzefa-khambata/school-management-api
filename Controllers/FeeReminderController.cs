using HSMS.API.BO;
using HSMS.API.Repository;
using HSMS.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HSMS.API.Controllers
{
    // Emails a parent about the fees that are still open
    [Authorize(Roles = "Admin")]
    [ApiController]
    [Route("api/[controller]")]
    public class FeeReminderController : ControllerBase
    {
        private readonly NotificationRepository _notificationRepository;
        private readonly StudentRepository _studentRepository;
        private readonly SchoolRepository _schoolRepository;
        private readonly BrevoEmailService _email;

        public FeeReminderController(
            NotificationRepository notificationRepository,
            StudentRepository studentRepository,
            SchoolRepository schoolRepository,
            BrevoEmailService email)
        {
            _notificationRepository = notificationRepository;
            _studentRepository = studentRepository;
            _schoolRepository = schoolRepository;
            _email = email;
        }

        // SEND REMINDER
        [HttpPost]
        [Route("SendReminder")]
        public async Task<IActionResult> SendReminder(FeeReminderBO Data)
        {
            string? LoginID = HttpContext.User.Identity?.Name;

            var items = (Data.Items ?? new List<FeeReminderItemBO>()).Where(item => item.Amount > 0).ToList();
            if (items.Count == 0) return BadRequest(new { message = "Choose at least one fee." });

            var student = _studentRepository.GetStudentList().FirstOrDefault(row => row.StudentId == Data.StudentId);
            if (student == null) return NotFound(new { message = "This student was not found." });

            string email = student.ParentEmail?.Trim() ?? string.Empty;
            if (!email.Contains('@')) return BadRequest(new { message = "This student has no parent email." });

            SchoolBO school = _schoolRepository.GetSchoolOrEmpty();
            string html = FeeReminderEmail.Build(
                school, student.StudentName,
                string.Join("-", new[] { student.ClassName, student.SectionName }.Where(part => !string.IsNullOrWhiteSpace(part))),
                items, DateTime.Today);

            string? messageId = null;
            string? error = null;
            try
            {
                var sent = await _email.SendAsync(
                    email, string.IsNullOrWhiteSpace(student.FatherGuardianName) ? "Parent" : student.FatherGuardianName,
                    $"Fee reminder for {student.StudentName} - {ReceiptEmail.SchoolName(school)}", html);
                messageId = sent.MessageId;
                if (!sent.Ok) error = sent.Error ?? "The email service gave no reason.";
            }
            catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException)
            {
                error = exception.Message;
            }

            Log(Data.StudentId, email, messageId, error, LoginID);

            if (error != null)
            {
                return StatusCode(502, new { message = "The email service did not accept the email. The reason is in the API window." });
            }
            return Ok(new { result = true });
        }

        // GET LAST REMINDER - so a parent does not get the same email twice in a day
        [HttpGet]
        [Route("GetLastReminder/{studentId:int}")]
        public JsonResult GetLastReminder(int studentId)
        {
            DateTime? result = _notificationRepository.GetNotificationLogList(studentId)
                .Where(row => row.StudentId == studentId && row.NotificationType == "FeeReminder" && row.Status == "Sent")
                .Select(row => (DateTime?)row.CreatedOn)
                .Max();
            return new JsonResult(new { result = result });
        }

        // The email is already sent, so a problem with the log must not look like a failure
        private void Log(int studentId, string email, string? messageId, string? error, string? loginID)
        {
            if (error != null) Console.WriteLine($"Fee reminder to student {studentId} was not sent: {error}");
            try
            {
                _notificationRepository.AddNotificationLog(new NotificationBO
                {
                    StudentId = studentId,
                    Channel = "Email",
                    NotificationType = "FeeReminder",
                    Recipient = email,
                    Status = error == null ? "Sent" : "Failed",
                    ProviderMessageId = messageId!,
                    ErrorMessage = (error?.Length > 900 ? error[..900] : error)!,
                    CreatedBy = loginID!
                });
            }
            catch (Exception exception)
            {
                Console.WriteLine($"Fee reminder to student {studentId} could not be logged: {exception.Message}");
            }
        }
    }
}
