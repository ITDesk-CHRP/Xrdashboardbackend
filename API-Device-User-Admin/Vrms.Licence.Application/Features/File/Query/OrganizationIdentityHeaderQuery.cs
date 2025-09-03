using AutoMapper;
using MediatR;
using Vrms.Common.Error.Result;
using Vrms.Common.Models.Identity.Organization;
using Vrms.Licence.Domain.Interface;
using Vrms.Licence.Domain.Interface.Organization;
using Vrms.Licence.Domain.Models.Request;

namespace Vrms.Licence.Application.Features.Organization.Query;

public class OrganizationIdentityHeaderQuery : IRequest<Result>
{
    public string? OrganizationId { get; init; }
    

    internal class OrganizationIdentityHeaderQueryHandler(
        IOrganizationIdentityRepository organizationRepository,
        IMapper mapper,
        IHub sentryHub,
        IMongoIdentityDbSessionService mongoDbSessionService
    )
        : IRequestHandler<OrganizationIdentityHeaderQuery, Result>
    {
        private readonly IMapper _mapper = mapper;

        public async Task<Result> Handle(OrganizationIdentityHeaderQuery request, CancellationToken cancellationToken)
        {
            OrganizationHeaderRequest organizationIdentityRequest = new OrganizationHeaderRequest()
            {
                OrganizationId = request.OrganizationId
            };
            var result = organizationRepository.OrganizationIdentityHeaderDetail(organizationIdentityRequest, cancellationToken);
            return await result;
        }
    }
}