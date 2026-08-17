using Microsoft.Extensions.Logging;
using Payment.Domain.Interfaces;
using Polly;
using Polly.Retry;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Payment.Infrastructure.Services
{
    public class FakePaymentGateway : IPaymentGateway
    {
        private readonly ILogger<FakePaymentGateway> _logger;
        private readonly AsyncRetryPolicy _retryPolicy;
        private static int _globalAttempt = 0;

        public FakePaymentGateway(ILogger<FakePaymentGateway> logger)
        {
            _logger = logger;

            // Polly Retry Policy
            _retryPolicy = Policy
                .Handle<HttpRequestException>()
                .Or<TimeoutException>()
                .WaitAndRetryAsync(
                    retryCount: 3,
                    sleepDurationProvider: attempt => TimeSpan.FromSeconds(Math.Pow(2, attempt)), // 2s, 4s, 8s
                    onRetry: (exception, timespan, retryCount, context) =>
                    {
                        _logger.LogWarning(
                            "POLLY RETRY → Attempt {RetryCount} after {Delay}s | Error: {Error}",
                            retryCount,
                            timespan.TotalSeconds,
                            exception.Message);
                    });
        }

        public async Task<string> ChargeAsync(Guid userId, decimal amount, string currency, CancellationToken ct = default)
        {
            return await _retryPolicy.ExecuteAsync(async () =>
            {
                _globalAttempt++;
                _logger.LogInformation("===== Fake Gateway Call Attempt: {Attempt} =====", _globalAttempt);

               
                if (_globalAttempt <= 2)
                {
                    throw new HttpRequestException($"Simulated transient failure on attempt {_globalAttempt}");
                }

               
                await Task.Delay(300, ct);
                var reference = $"FAKE-GW-{Guid.NewGuid():N}".ToUpper();
                _logger.LogInformation("Gateway Success → Reference: {Reference}", reference);

                return reference;
            });
        }
    }
}
