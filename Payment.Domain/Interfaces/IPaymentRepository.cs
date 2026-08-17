
using PaymentEntity = Payment.Domain.Entitites.Payment;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Payment.Domain.Interfaces
{
    public interface IPaymentRepository
    {
        Task AddAsync(PaymentEntity payment, CancellationToken ct = default);
        Task<PaymentEntity?> GetByIdempotencyKeyAsync(Guid userId, string key, CancellationToken ct = default);
    }

    
}
