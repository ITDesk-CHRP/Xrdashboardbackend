using FluentValidation;
using Mediator;
using MediatR;
using Vrms.Common.Error.Result;

namespace Vrms.Common.Error.Beahaviors;

public class ValidationBehaviors<TRequest, TResponse>(IEnumerable<IValidator<TRequest>> validators)
    : Mediator.IPipelineBehavior<TRequest, Result<TResponse>>
    where TRequest : Mediator.IRequest<Result<TResponse>>
{
    public ValueTask<Result<TResponse>> Handle(TRequest message, CancellationToken cancellationToken,
        MessageHandlerDelegate<TRequest, Result<TResponse>> next)
    {
        throw new NotImplementedException();
    }

    public async Task<Result<TResponse>> Handle(TRequest request, RequestHandlerDelegate<Result<TResponse>> next,
        CancellationToken cancellationToken)
    {
        // Pre-processing: Validation
        if (validators.Any())
        {
            var context = new ValidationContext<TRequest>(request);
            var validationResults =
                await Task.WhenAll(validators.Select(v => v.ValidateAsync(context, cancellationToken)));

            var failures = validationResults
                .SelectMany(r => r.Errors)
                .Where(f => f != null)
                .ToList();

            if (failures.Any())
            {
                var errorDetails = failures.Select(f => new ResponseDetails
                {
                    Message = f.ErrorMessage,
                    Code = f.PropertyName // Optional: Capture the property name if available
                }).ToList();

                // Return a validation failure result
                return Result<TResponse>.Failure("ValidationError", "Critical", errorDetails);
            }
        }

        // Proceed to the next behavior or handler
        return await next();
    }
}