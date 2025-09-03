using MongoDB.Driver;
using Vrms.Common.Error.Result;
using Vrms.Common.Models.Identity.User;

namespace Vrms.Customer.Domain.Interface.User;

public interface IRegistrationRepository
{
   

    Task<Result> LoginAsync(LoginRequest loginRequest, IClientSessionHandle session,
        CancellationToken cancellationToken);

    // Task<Result> ForgetPassword(ForgetPasswordRequest forgetPasswordRequest, IClientSessionHandle session,
    //     CancellationToken cancellationToken);
}