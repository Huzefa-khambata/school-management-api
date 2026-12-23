using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Options;

namespace HSMS.API.Services
{
    public class BrevoSettings
    {
        public string? ApiKey { get; set; }
        public string? SenderEmail { get; set; }
        public string? SenderName { get; set; }
    }

    public class BrevoEmailService
    {
        private readonly HttpClient _http;
        private readonly BrevoSettings _settings;

        public BrevoEmailService(HttpClient http, IOptions<BrevoSettings> settings)
        {
            _http = http;
            _settings = settings.Value;
        }

        public async Task<(bool Ok, string? MessageId, string? Error)> SendAsync(
            string toEmail, string toName, string subject, string htmlContent)
        {
            var payload = new
            {
                sender = new { name = _settings.SenderName, email = _settings.SenderEmail },
                to = new[] { new { email = toEmail, name = toName } },
                subject = subject,
                htmlContent = htmlContent
            };

            var request = new HttpRequestMessage(HttpMethod.Post, "https://api.brevo.com/v3/smtp/email");
            request.Headers.Add("api-key", _settings.ApiKey);
            request.Headers.Add("accept", "application/json");
            request.Content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");

            var response = await _http.SendAsync(request);
            string body = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                return (false, null, body.Length > 900 ? body.Substring(0, 900) : body);

            using var doc = JsonDocument.Parse(body);
            string? messageId = doc.RootElement.TryGetProperty("messageId", out var id) ? id.GetString() : null;
            return (true, messageId, null);
        }
    }
}