using Microsoft.EntityFrameworkCore;
using Payment.Domain.Entitites;
using Payment.Domain.Interfaces;
using Payment.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Payment.Infrastructure.Repository
{
    public class IdempotencyRepository : IIdempotencyRepository
    {
        private readonly ApplicationDbContext _context;

        public IdempotencyRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(IdempotencyRecord record, CancellationToken ct = default)
        {
            await _context.IdempotencyRecords.AddAsync(record, ct);
        }

        public async Task<IdempotencyRecord?> GetAsync(string key, CancellationToken ct = default)
        {
            return await _context.IdempotencyRecords
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Key == key, ct);
        }
    }
}
