using AutoMapper;
using Avinyacrm.Common.Error.Result;
using Avinyacrm.Common.Models.Identity.Organization;
using Avinyacrm.Identity.Domain.Interface;
using Avinyacrm.Identity.Domain.Interface.Organization;
using MediatR;

namespace Avinyacrm.Identity.Application.Features.Organization.Query;

public class OrganizationProfileQuery : IRequest<Result>
{
    public string? LicenceGuid { get; init; }
    public string? UserGuid { get; init; }

    internal class OrganizationProfileQueryHandler(
        IOrganizatioIdentityRepository organizationRepository,
        IMapper mapper,
        IHub sentryHub,
        IMongoIdentityDbSessionService mongoDbSessionService
    )
        : IRequestHandler<OrganizationProfileQuery, Result>
    {
        private readonly IMapper _mapper = mapper;

        public async Task<Result> Handle(OrganizationProfileQuery request, CancellationToken cancellationToken)
        {
            var organizationIdentityRequest = mapper.Map<OrganizationIdentityRequest>(request);
            var result = organizationRepository.OrganizationDetail(organizationIdentityRequest, cancellationToken);
            return await result;
        }
    }
}