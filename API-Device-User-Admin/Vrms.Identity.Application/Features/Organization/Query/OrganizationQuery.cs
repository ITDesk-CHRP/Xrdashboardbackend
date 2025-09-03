using AutoMapper;
using Avinyacrm.Common.Error.Result;
using Avinyacrm.Common.Models.Identity.Organization;
using Avinyacrm.Identity.Domain.Interface;
using Avinyacrm.Identity.Domain.Interface.Organization;
using MediatR;

namespace Avinyacrm.Identity.Application.Features.Organization.Query;

public class OrganizationIdentityQuery : IRequest<Result>
{
    public string? LicenceGuid { get; init; }
    public string? OrganizationGuid { get; init; }

    internal class OrganizationIdentityQueryHandler(
        IOrganizatioIdentityRepository organizationRepository,
        IMapper mapper,
        IHub sentryHub,
        IMongoIdentityDbSessionService mongoDbSessionService
    )
        : IRequestHandler<OrganizationIdentityQuery, Result>
    {
        private readonly IMapper _mapper = mapper;

        public async Task<Result> Handle(OrganizationIdentityQuery request, CancellationToken cancellationToken)
        {
            var loginRequest = mapper.Map<OrganizationProfileRequest>(request);
            var result = organizationRepository.OrganizationProfileDetail(loginRequest, cancellationToken);
            return await result;
        }
    }
}