using Vrms.Common.Models.Other;

namespace Vrms.GlobalData.Application.Interface;

public interface ISystemSessionService
{
    Task<SystemSessionDetails?> ValidateSessionAsync(string createdBy, string sessionId,
        CancellationToken cancellationToken);
}