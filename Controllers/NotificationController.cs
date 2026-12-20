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
        private readonly TwilioWhatsAppService _whatsApp;

        public NotificationController(NotificationRepository repo, TwilioWhatsAppService whatsApp)
        {
            _repo = repo;
            _whatsApp = whatsApp;
        }

        [HttpPost("SendFeeReceipt")]
        [Authorize(Roles = "Admin")]
        public async Task<JsonResult> SendFeeReceipt([FromBody] SendReceiptBO data)
        {
            string LoginID = HttpContext.User.Identity.Name;

            string message =
                $"Hello {data.StudentName}, we have received your payment of Rs. {data.Amount:N2} " +
                $"towards {data.FeeName ?? "school fees"}. Receipt No: {data.ReceiptNo}. Thank you.";

            var result = await _whatsApp.SendTextAsync(data.ParentContact, message);

            _repo.AddNotificationLog(new NotificationBO
            {
                StudentId = data.StudentId,
                Channel = "WhatsApp",
                NotificationType = "FeeReceipt",
                Recipient = TwilioWhatsAppService.NormalizePhone(data.ParentContact),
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