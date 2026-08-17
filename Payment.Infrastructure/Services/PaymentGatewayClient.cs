using Payment.Domain.Interfaces;
using Payment.Infrastructure.Model;
using Polly;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Payment.Infrastructure.Services
{
    public class PaymentGatewayClient : IPaymentGateway
    {
        private readonly HttpClient _http;
        private readonly IAsyncPolicy<HttpResponseMessage> _retryPolicy;

        public PaymentGatewayClient(HttpClient http)
        {
            _http = http;

            _retryPolicy = Policy
                .HandleResult<HttpResponseMessage>(r => (int)r.StatusCode >= 500)
                .Or<HttpRequestException>()
                .Or<TimeoutException>()
                .WaitAndRetryAsync(3, attempt => TimeSpan.FromSeconds(Math.Pow(2, attempt)));
        }

        public async Task<string> ChargeAsync(Guid userId, decimal amount, string currency, CancellationToken ct = default)
        {
            var response = await _retryPolicy.ExecuteAsync(async () =>
            {
                var content = new StringContent(
                    JsonSerializer.Serialize(new { userId, amount, currency }),
                    Encoding.UTF8,
                    "application/json");

                return await _http.PostAsync("/charge", content, ct);
            });

            response.EnsureSuccessStatusCode();
            var body = await response.Content.ReadFromJsonAsync<GatewayResponse>(cancellationToken: ct);
            return body?.Reference ?? throw new InvalidOperationException("No gateway reference");
        }
    }
}
