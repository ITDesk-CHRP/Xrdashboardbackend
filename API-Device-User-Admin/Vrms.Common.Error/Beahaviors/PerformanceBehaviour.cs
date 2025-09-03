using System.Diagnostics;
using Mediator;
using Microsoft.Extensions.Logging;

namespace Vrms.Common.Error.Beahaviors;

public class PerformanceBehaviour<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>, IMessage
{
    private readonly ILogger<TRequest> _logger;
    private readonly Stopwatch _timer;

    public PerformanceBehaviour(ILogger<TRequest> logger)
    {
        _timer = new Stopwatch();
        _logger = logger;
    }

    public async ValueTask<TResponse> Handle(TRequest message, CancellationToken cancellationToken,
        MessageHandlerDelegate<TRequest, TResponse> next)
    {
        _timer.Start();

        var response = await next(message, cancellationToken);
        var elapsedMilliseconds = _timer.ElapsedMilliseconds;

        // any request taking longer than 2 seconds should be reported
        if (elapsedMilliseconds > 2000)
        {
            var requestName = typeof(TRequest).Name;

            _logger.LogWarning("Long running request: {name} ({elapsedMilliseconds} milliseconds) {@Request}]",
                requestName, elapsedMilliseconds, message);
        }

        return response;
    }
}