using Payment.Domain.Entitites.Common;
using Payment.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Payment.Domain.Entitites
{
    public class Payment : BaseEntities
    {
        public Guid UserId { get; private set; }
        public decimal Amount { get; private set; }
        public string Currency { get; private set; } = null!;
        public PaymentStatus Status { get; private set; }
        public string IdempotencyKey { get; private set; } = null!;
        public string? GatewayReference { get; private set; }

        private Payment() { }

        public static Payment Create(Guid userId, decimal amount, string currency, string idempotencyKey)
        {
            if (amount <= 0) throw new DomainExceptions("Amount must be greater than zero");
            if (string.IsNullOrWhiteSpace(currency) || currency.Length != 3)
                throw new DomainExceptions("Invalid currency");

            return new Payment
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                Amount = amount,
                Currency = currency.ToUpperInvariant(),
                Status = PaymentStatus.Pending,
                IdempotencyKey = idempotencyKey,
                CreatedAt = DateTime.UtcNow
            };
        }

        public void MarkAsSuccess(string gatewayReference)
        {
            if (Status != PaymentStatus.Pending)
                throw new DomainExceptions("Only pending payments can be marked as success");

            Status = PaymentStatus.Success;
            GatewayReference = gatewayReference;
            UpdatedAt = DateTime.UtcNow;
        }
    }

    public enum PaymentStatus { Pending = 0, Success = 1, Failed = 2 }
}
