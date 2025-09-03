using AutoMapper;
using Avinyacrm.Common.Error.Result;
using Avinyacrm.Common.Models.Identity.Organization;
using Avinyacrm.Identity.Domain.Interface;
using Avinyacrm.Identity.Domain.Interface.Organization;
using MediatR;

namespace Avinyacrm.Identity.Application.Features.License.Query;

public class OrganizationQuery : IRequest<Result>
{
    public string? LicenceGuid { get; init; }
    public string? UserGuid { get; init; }

    internal class OrganizationQueryHandler(
        IOrganizatioIdentityRepository organizationRepository,
        IMapper mapper,
        IHub sentryHub,
        IMongoIdentityDbSessionService mongoDbSessionService
    )
        : IRequestHandler<OrganizationQuery, Result>
    {
        private readonly IMapper _mapper = mapper;

        public async Task<Result> Handle(OrganizationQuery request, CancellationToken cancellationToken)
        {
            var loginRequest = mapper.Map<OrganizationIdentityRequest>(request);
            var result = organizationRepository.OrganizationDetail(loginRequest, cancellationToken);
            return await result;
        }
    }
}