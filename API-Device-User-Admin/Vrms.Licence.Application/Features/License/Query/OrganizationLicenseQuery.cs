using AutoMapper;
using MediatR;
using Vrms.Common.Error.Result;
using Vrms.Licence.Domain.DTO_s;
using Vrms.Licence.Domain.Interface;
using Vrms.Licence.Domain.Interface.Licence;

namespace Vrms.Licence.Application.Features.License.Query;


public class OrganizationLicenseQuery : IRequest<Result>
{
    public string? OrganizationId { get; init; }

    internal class OrganizationLicenseQueryHandler(
        ILicenceIdentityRepository licenceIdentityRepository,
        IMapper mapper,
        IHub sentryHub,
        IMongoIdentityDbSessionService mongoDbSessionService
    )
        : IRequestHandler<OrganizationLicenseQuery, Result>
    {
        private readonly IMapper _mapper = mapper;

        public async Task<Result> Handle(OrganizationLicenseQuery request, CancellationToken cancellationToken)
        {
            var tableLicenceRequest = new OrganizationLicenceRequest()
            {
               OrganizationId = request.OrganizationId,
            };
            var result = licenceIdentityRepository.OrganizationLicenceRequest(tableLicenceRequest, cancellationToken);
            return await result;
        }

    
    }
}