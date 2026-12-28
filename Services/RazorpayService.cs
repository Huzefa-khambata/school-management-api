using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Options;

namespace HSMS.API.Services
{
    public class RazorpaySettings
    {
        public string? KeyId { get; set; }
        public string? KeySecret { get; set; }
    }

    // Talks to Razorpay. Amounts here are in rupees; Razorpay itself counts in paise.
    public class RazorpayService
    {
        private const string BaseUrl = "https://api.razorpay.com/v1/";
        private readonly HttpClient _http;
        private readonly RazorpaySettings _settings;

        public RazorpayService(HttpClient http, IOptions<RazorpaySettings> settings)
        {
            _http = http;
            _settings = settings.Value;
        }

        public string? KeyId => _settings.KeyId;

        public bool IsReady =>
            !string.IsNullOrWhiteSpace(_settings.KeyId) && !string.IsNullOrWhiteSpace(_settings.KeySecret);

        public async Task<string> CreateOrder(int amount, string admissionNumber)
        {
            using JsonDocument order = await Send(HttpMethod.Post, "orders", new
            {
                amount = amount * 100L,
                currency = "INR",
                receipt = $"fee-{DateTime.UtcNow:yyyyMMddHHmmssfff}",
                notes = new { admissionNumber = admissionNumber }
            });
            return order.RootElement.GetProperty("id").GetString()!;
        }

        // The payment that settled the order, or null when nothing was paid (yet)
        public async Task<(string PaymentId, string Method)?> GetSettledPayment(string orderId, int amount)
        {
            using JsonDocument list = await Send(HttpMethod.Get, $"orders/{orderId}/payments", null);

            foreach (JsonElement payment in list.RootElement.GetProperty("items").EnumerateArray())
            {
                string status = payment.GetProperty("status").GetString() ?? "";
                string id = payment.GetProperty("id").GetString()!;

                if (payment.GetProperty("amount").GetInt64() != amount * 100L) continue;

                // taken from the parent but not claimed yet: without this Razorpay gives it back
                if (status == "authorized")
                {
                    using JsonDocument captured = await Send(
                        HttpMethod.Post, $"payments/{id}/capture", new { amount = amount * 100L, currency = "INR" });
                    status = captured.RootElement.GetProperty("status").GetString() ?? "";
                }

                if (status == "captured")
                {
                    return (id, payment.TryGetProperty("method", out var method) ? method.GetString() ?? "" : "");
                }
            }

            return null;
        }

        private async Task<JsonDocument> Send(HttpMethod method, string path, object? payload)
        {
            using var request = new HttpRequestMessage(method, BaseUrl + path);
            request.Headers.Authorization = new AuthenticationHeaderValue(
                "Basic",
                Convert.ToBase64String(Encoding.UTF8.GetBytes($"{_settings.KeyId}:{_settings.KeySecret}")));
            if (payload != null)
            {
                request.Content = new StringContent(
                    JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");
            }

            using HttpResponseMessage response = await _http.SendAsync(request);
            string body = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                throw new ApplicationException($"Razorpay {(int)response.StatusCode} - {body}");
            }
            return JsonDocument.Parse(body);
        }
    }
}
