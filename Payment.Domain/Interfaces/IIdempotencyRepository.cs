using Payment.Domain.Entitites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Payment.Domain.Interfaces
{
    public interface IIdempotencyRepository
    {
        Task<IdempotencyRecord?> GetAsync(string key, CancellationToken ct = default);
        Task AddAsync(IdempotencyRecord record, CancellationToken ct = default);
    }

   
}
