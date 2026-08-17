using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Payment.Domain.Entitites
{
    public class IdempotencyRecord
    {
        public string Key { get; set; } = null!;
        public string RequestHash { get; set; } = null!;
        public int ResponseStatusCode { get; set; }
        public string ResponseBody { get; set; } = null!;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? ExpiresAt { get; set; }
    }
}
