using MongoDB.Driver;
using Vrms.Common.Entity.Identity.Organization;
using Vrms.Common.Error.Result;
using Vrms.Common.Models.Identity.Organization;
using Vrms.Licence.Domain.Models.Request;

namespace Vrms.Licence.Domain.Interface.Organization;

public interface IOrganizationIdentityRepository
{
    Task<Result> CreateOrganization(OrganizationRequest userMasterEntity, IClientSessionHandle session,
        CancellationToken cancellationToken);

    Task<Result> TableDetail(TableOrganizationRequest organizationRequest,
        CancellationToken cancellationToken);
    Task<Result> TableChildOrganizationDetail(TableChildOrganizationRequest organizationRequest,
        CancellationToken cancellationToken);

    Task<Result> OrganizationIdentityHeaderDetail(OrganizationHeaderRequest organizationRequest,
        CancellationToken cancellationToken);
    Task<Result> AutoCompleteOrganizationQuery(AutoCompleteOrganizationRequest organizationRequest,
        CancellationToken cancellationToken);
}