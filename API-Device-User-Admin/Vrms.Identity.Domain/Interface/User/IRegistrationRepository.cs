using MongoDB.Driver;
using Vrms.Common.Entity.Identity.UserManagement;
using Vrms.Common.Error.Result;
using Vrms.Common.Models.Identity.User;

namespace Vrms.Identity.Domain.Interface.User;

public interface IRegistrationRepository
{
    Task<Result> CreateRegistrationAsync(UserMasterIdentityEntity userMasterEntity, IClientSessionHandle session,
        CancellationToken cancellationToken);

    Task<Result> LoginAsync(LoginRequest loginRequest, IClientSessionHandle session,
        CancellationToken cancellationToken);

    Task<Result> ForgetPassword(ForgetPasswordRequest forgetPasswordRequest, IClientSessionHandle session,
        CancellationToken cancellationToken);
}