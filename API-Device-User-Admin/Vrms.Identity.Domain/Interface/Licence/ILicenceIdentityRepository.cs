using Avinyacrm.Common.Error.Result;
using Avinyacrm.Common.Models.Identity.License;
using MongoDB.Driver;

namespace Avinyacrm.Identity.Domain.Interface.Licence;

public interface ILicenceIdentityRepository
{
    Task<Result> CreateLicence(LicenceIdentityGenrateRequest request, IClientSessionHandle session,
        CancellationToken cancellationToken);

    // Task<Result> CheckProductSubscriptionStatus(LicenceGenrateRequest organizationRequest,
    //     CancellationToken cancellationToken);
}