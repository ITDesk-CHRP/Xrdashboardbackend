using Mediator;
using Microsoft.Extensions.Logging;

namespace Vrms.Common.Error.Beahaviors;

public class LoggingBehaviour<TMessage, TResponse>(ILogger<TMessage> logger)
    : IPipelineBehavior<TMessage, TResponse>
    where TMessage : IMessage
{
    public async ValueTask<TResponse> Handle(TMessage message, CancellationToken cancellationToken,
        MessageHandlerDelegate<TMessage, TResponse> next)
    {
        var requestName = typeof(TMessage).Name;
        logger.LogInformation("NetWebApiTemplate Request: {name}, {@Request}", requestName, message);

        return await next(message, cancellationToken);
    }
}