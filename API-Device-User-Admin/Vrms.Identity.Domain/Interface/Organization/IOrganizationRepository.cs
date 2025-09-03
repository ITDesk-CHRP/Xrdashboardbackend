using Avinyacrm.Common.Entity.Identity.Organization;
using Avinyacrm.Common.Error.Result;
using Avinyacrm.Common.Models.Identity.Organization;
using MongoDB.Driver;

namespace Avinyacrm.Identity.Domain.Interface.Organization;

public interface IOrganizatioIdentityRepository
{
    Task<Result> CreateOrganization(OrganizationIdentityEntity userMasterEntity, IClientSessionHandle session,
        CancellationToken cancellationToken);

    Task<Result> OrganizationDetail(OrganizationIdentityRequest organizationRequest,
        CancellationToken cancellationToken);

    Task<Result> OrganizationProfileDetail(OrganizationProfileRequest organizationRequest,
        CancellationToken cancellationToken);
}