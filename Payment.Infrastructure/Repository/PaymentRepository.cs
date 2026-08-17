using Microsoft.EntityFrameworkCore;
using Payment.Domain.Interfaces;
using Payment.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PaymentEntity = Payment.Domain.Entitites.Payment;



namespace Payment.Infrastructure.Repository
{
    public  class PaymentRepository : IPaymentRepository
    {
        private readonly ApplicationDbContext _context;

        public PaymentRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(PaymentEntity payment, CancellationToken ct = default)
        {
            await _context.Payments.AddAsync(payment, ct);
        }

        public async Task<PaymentEntity?> GetByIdempotencyKeyAsync(Guid userId, string key, CancellationToken ct = default)
        {
            return await _context.Payments
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.UserId == userId && x.IdempotencyKey == key, ct);
        }
    }
}
