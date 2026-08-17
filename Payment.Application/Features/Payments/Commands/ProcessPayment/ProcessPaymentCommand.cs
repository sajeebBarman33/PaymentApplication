using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Payment.Application.Features.Payments.Commands.ProcessPayment
{
    public record ProcessPaymentCommand(
    Guid UserId,
    decimal Amount,
    string Currency,
    string IdempotencyKey
) : IRequest<ProcessPaymentResult>;

    public record ProcessPaymentResult(
        Guid PaymentId,
        string Status,
        decimal Amount,
        string Currency,
        string? GatewayReference,
        int StatusCode
    );
}
