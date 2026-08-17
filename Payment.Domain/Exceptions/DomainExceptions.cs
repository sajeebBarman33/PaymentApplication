using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Payment.Domain.Exceptions
{
    public class DomainExceptions : Exception
    {
        public DomainExceptions(string message) : base(message) { }
    }

    public class IdempotencyConflictException : DomainExceptions
    {
        public IdempotencyConflictException()
            : base("Idempotency key already used with a different payload") { }
    }

    public class ConcurrentPaymentException : DomainExceptions
    {
        public ConcurrentPaymentException()
            : base("Payment is currently being processed") { }
    }

}
