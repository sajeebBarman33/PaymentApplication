
using PaymentEntity = Payment.Domain.Entitites.Payment;
using MediatR;
using Microsoft.Extensions.Logging;
using Payment.Domain.Entitites;
using Payment.Domain.Exceptions;
using Payment.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using System.Security.Cryptography;

namespace Payment.Application.Features.Payments.Commands.ProcessPayment
{
    public class ProcessPaymentCommandHandler : IRequestHandler<ProcessPaymentCommand, ProcessPaymentResult>
    {
        private readonly IPaymentRepository _paymentRepo;
        private readonly IIdempotencyRepository _idempotencyRepo;
        private readonly IPaymentGateway _gateway;
        private readonly IDistributedLock _lock;
        private readonly IUnitOfWork _uow;
        private readonly ILogger<ProcessPaymentCommandHandler> _logger;

        public ProcessPaymentCommandHandler(
            IPaymentRepository paymentRepo,
            IIdempotencyRepository idempotencyRepo,
            IPaymentGateway gateway,
            IDistributedLock @lock,
            IUnitOfWork uow,
            ILogger<ProcessPaymentCommandHandler> logger)
        {
            _paymentRepo = paymentRepo;
            _idempotencyRepo = idempotencyRepo;
            _gateway = gateway;
            _lock = @lock;
            _uow = uow;
            _logger = logger;
        }

        public async Task<ProcessPaymentResult> Handle(ProcessPaymentCommand request, CancellationToken ct)
        {
            var requestHash = ComputeHash(request);

            // 1. Distributed Lock (prevent concurrent processing of same key)
            await using var lockHandle = await _lock.AcquireAsync(
                $"payment:lock:{request.IdempotencyKey}",
                TimeSpan.FromSeconds(30),
                ct);

            if (lockHandle is null)
                throw new ConcurrentPaymentException();

            // 2. Idempotency check
            var existing = await _idempotencyRepo.GetAsync(request.IdempotencyKey, ct);
            if (existing is not null)
            {
                if (existing.RequestHash == requestHash)
                {
                    var cached = JsonSerializer.Deserialize<ProcessPaymentResult>(existing.ResponseBody)!;
                    return cached with { StatusCode = existing.ResponseStatusCode };
                }

                throw new IdempotencyConflictException();
            }

            // 3. Transaction boundary
            await _uow.BeginTransactionAsync(ct);

            try
            {
                var payment = PaymentEntity.Create(
                    request.UserId,
                    request.Amount,
                    request.Currency,
                    request.IdempotencyKey);

                await _paymentRepo.AddAsync(payment, ct);

                // 4. Call external gateway (retries handled by Polly in Infrastructure)
                var gatewayRef = await _gateway.ChargeAsync(
                    request.UserId,
                    request.Amount,
                    request.Currency,
                    ct);

                payment.MarkAsSuccess(gatewayRef);

                var result = new ProcessPaymentResult(
                    payment.Id,
                    payment.Status.ToString(),
                    payment.Amount,
                    payment.Currency,
                    payment.GatewayReference,
                    StatusCodes.Status201Created);

                // 5. Persist idempotency record
                var idemRecord = new IdempotencyRecord
                {
                    Key = request.IdempotencyKey,
                    RequestHash = requestHash,
                    ResponseStatusCode = 201,
                    ResponseBody = JsonSerializer.Serialize(result),
                    ExpiresAt = DateTime.UtcNow.AddHours(72)
                };

                await _idempotencyRepo.AddAsync(idemRecord, ct);
                await _uow.SaveChangesAsync(ct);
                await _uow.CommitTransactionAsync(ct);

                return result;
            }
            catch
            {
                await _uow.RollbackTransactionAsync(ct);
                throw;
            }
        }

        private static string ComputeHash(ProcessPaymentCommand cmd)
        {
            var payload = $"{cmd.UserId}|{cmd.Amount:F2}|{cmd.Currency.ToUpperInvariant()}";
            var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(payload));
            return Convert.ToHexString(bytes);
        }
    }
}
