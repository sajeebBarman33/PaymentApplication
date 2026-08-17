using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Payment.Infrastructure.Model
{
    public class GatewayResponse
    {
        public string? Reference { get; set; }
        public string? Status { get; set; }
        public string? Message { get; set; }
    }
}
