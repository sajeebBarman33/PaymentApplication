using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Payment.Domain.Exceptions;

namespace Payment.API.Middleware
{
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionHandlingMiddleware> _logger;

        public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (ValidationException ex)
            {
                await WriteProblem(context, StatusCodes.Status400BadRequest, "Validation failed", ex.Errors);
            }
            catch (IdempotencyConflictException)
            {
                await WriteProblem(context, StatusCodes.Status409Conflict, "Idempotency key conflict");
            }
            catch (ConcurrentPaymentException)
            {
                await WriteProblem(context, StatusCodes.Status429TooManyRequests, "Payment is being processed. Please retry later.");
            }
            catch (DomainExceptions ex)
            {
                await WriteProblem(context, StatusCodes.Status422UnprocessableEntity, ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unhandled exception");
                await WriteProblem(context, StatusCodes.Status500InternalServerError, "An unexpected error occurred");
            }
        }

        private static async Task WriteProblem(HttpContext ctx, int status, string title, object? errors = null)
        {
            ctx.Response.StatusCode = status;
            ctx.Response.ContentType = "application/problem+json";

            var problem = new ProblemDetails
            {
                Status = status,
                Title = title,
                Instance = ctx.Request.Path
            };

            if (errors is not null)
                problem.Extensions["errors"] = errors;

            await ctx.Response.WriteAsJsonAsync(problem);
        }

    }
}
