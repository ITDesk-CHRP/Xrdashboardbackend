using AutoMapper;
using MediatR;
using Vrms.Common.Error.Result;
using Vrms.Common.Models.Identity.Organization;
using Vrms.Licence.Domain.DTO_s;
using Vrms.Licence.Domain.Interface;
using Vrms.Licence.Domain.Interface.Licence;
using Vrms.Licence.Domain.Interface.Organization;
using Vrms.Licence.Domain.Models.Request;

namespace Vrms.Licence.Application.Features.Organization.Query;

public class OrganizationLicenceQuery : IRequest<Result>
{
    public string? OrganizationId { get; init; }="all";
    // public string? SearchValue { get; init; }
    // public string? SortColumn { get; init; }
    // public string? SortOrder { get; init; }
    // public string? Fields { get; init; }
    // public int PageNumber { get; init; } = 1;
    // public int PageSize { get; init; } = 10;

    internal class OrganizationLicenceQueryHandler(
        ILicenceIdentityRepository LicenceIdentityRepository,
        IMapper mapper,
        IHub sentryHub,
        IMongoIdentityDbSessionService mongoDbSessionService
    )
        : IRequestHandler<OrganizationLicenceQuery, Result>
    {
        private readonly IMapper _mapper = mapper;

        public async Task<Result> Handle(OrganizationLicenceQuery request, CancellationToken cancellationToken)
        {
            var tableOrganizationRequest = new OrganizationLicenceRequest
            {
                OrganizationId = request.OrganizationId,
                // SearchColumn = request.SearchColumn,
                // SearchValue = request.SearchValue,
                // SortColumn = request.SortColumn,
                // SortOrder = request.SortOrder,
                // Fields = request.Fields,
                // PageNumber = request.PageNumber,
                // PageSize = request.PageSize
            };
            var result = LicenceIdentityRepository.OrganizationLicenceRequest(tableOrganizationRequest, cancellationToken);
            return await result;
        }
    }
}