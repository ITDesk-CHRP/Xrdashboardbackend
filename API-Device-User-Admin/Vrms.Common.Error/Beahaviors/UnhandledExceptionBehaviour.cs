using Mediator;
using Microsoft.Extensions.Logging;

namespace Vrms.Common.Error.Beahaviors;

public class UnhandledExceptionBehaviour<TRequest, TResponse>(ILogger<TRequest> logger)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    public async ValueTask<TResponse> Handle(TRequest message, CancellationToken cancellationToken,
        MessageHandlerDelegate<TRequest, TResponse> next)
    {
        try
        {
            return await next(message, cancellationToken);
        }
        catch (Exception ex)
        {
            var requestName = typeof(TRequest).Name;

            logger.LogError(ex, "Net7WebApiTemplate Request: Unhandled Exception for request {Name} {@Request}",
                requestName, message);

            throw;
        }
    }
}