
using Vrms.Common.Models.Other;

namespace Vrms.Customer.Application.Interface;

public interface ISystemSessionService
{
    Task<SystemSessionDetails?> ValidateSessionAsync(string createdBy, string sessionId,
        CancellationToken cancellationToken);
}