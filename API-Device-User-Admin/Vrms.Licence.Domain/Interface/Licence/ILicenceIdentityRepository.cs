using MongoDB.Driver;
using Vrms.Common.Error.Result;
using Vrms.Common.Models.Identity.License;
using Vrms.Licence.Domain.DTO_s;

namespace Vrms.Licence.Domain.Interface.Licence;

public interface ILicenceIdentityRepository
{
    Task<Result> CreateLicence(LicenceIdentityGenrateRequest request, IClientSessionHandle session,
        CancellationToken cancellationToken);

    Task<Result> TableDetail(TableLicenceRequest organizationRequest,
        CancellationToken cancellationToken);
    Task<Result> OrganizationLicenceRequest(OrganizationLicenceRequest organizationRequest,
        CancellationToken cancellationToken);
}