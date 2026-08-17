using MediatR;
using Microsoft.AspNetCore.Mvc;
using Payment.Application.Features.Payments.Commands.ProcessPayment;

namespace Payment.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PaymentController : Controller
    {
        private readonly ISender _mediator;

        public PaymentController(ISender mediator) => _mediator = mediator;

        [HttpPost]
        [ProducesResponseType(typeof(ProcessPaymentResult), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
        public async Task<IActionResult> ProcessPayment(
            [FromBody] ProcessPaymentRequest request,
            [FromHeader(Name = "Idempotency-Key")] string idempotencyKey,
            CancellationToken ct)
        {
            var command = new ProcessPaymentCommand(
                request.UserId,
                request.Amount,
                request.Currency,
                idempotencyKey);

            var result = await _mediator.Send(command, ct);

            return StatusCode(result.StatusCode, result);
        }
    }

    public record ProcessPaymentRequest(Guid UserId, decimal Amount, string Currency);
}
