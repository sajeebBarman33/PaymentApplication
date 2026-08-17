using Polly;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Payment.Domain.Entitites;


namespace Payment.Domain.Interfaces
{
    public interface IPaymentGateway
    {
        Task<string> ChargeAsync(Guid userId, decimal amount, string currency, CancellationToken ct = default);
    }

    
    
}
