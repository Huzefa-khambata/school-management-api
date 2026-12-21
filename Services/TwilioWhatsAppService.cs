using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Options;

namespace HSMS.API.Services
{
    public class TwilioSettings
    {
        public string AccountSid { get; set; }
        public string AuthToken { get; set; }
        public string FromNumber { get; set; }
        public string? ContentSid { get; set; }
    }

    public class TwilioWhatsAppService
    {
        private readonly HttpClient _http;
        private readonly TwilioSettings _settings;

        public TwilioWhatsAppService(HttpClient http, IOptions<TwilioSettings> settings)
        {
            _http = http;
            _settings = settings.Value;
        }

        // Returns +91XXXXXXXXXX format
        public static string NormalizePhone(string phone)
        {
            string digits = new string((phone ?? "").Where(char.IsDigit).ToArray());
            if (digits.Length == 10) digits = "91" + digits;
            return "+" + digits;
        }

        public async Task<(bool Ok, string MessageId, string Error)> SendTextAsync(
            string to, string message, params string[] templateVars)
        {
            var fields = new Dictionary<string, string>
            {
                ["From"] = "whatsapp:" + _settings.FromNumber,
                ["To"] = "whatsapp:" + NormalizePhone(to)
            };

            if (!string.IsNullOrWhiteSpace(_settings.ContentSid))
            {
                var vars = new Dictionary<string, string>();
                for (int i = 0; i < templateVars.Length; i++)
                    vars[(i + 1).ToString()] = templateVars[i];

                fields["ContentSid"] = _settings.ContentSid;
                fields["ContentVariables"] = JsonSerializer.Serialize(vars);
            }
            else
            {
                fields["Body"] = message;
            }
            Console.WriteLine("Twilio request fields: " + string.Join(", ", fields.Keys));
            var form = new FormUrlEncodedContent(fields);

            var request = new HttpRequestMessage(HttpMethod.Post,
                $"https://api.twilio.com/2010-04-01/Accounts/{_settings.AccountSid}/Messages.json");
            request.Headers.Authorization = new AuthenticationHeaderValue("Basic",
                Convert.ToBase64String(Encoding.ASCII.GetBytes($"{_settings.AccountSid}:{_settings.AuthToken}")));
            request.Content = form;

            var response = await _http.SendAsync(request);
            string body = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                return (false, null, body.Length > 900 ? body.Substring(0, 900) : body);

            using var doc = JsonDocument.Parse(body);
            return (true, doc.RootElement.GetProperty("sid").GetString(), null);
        }
    }
}