using AutoMapper;
using MediatR;
using Vrms.Common.Error.Result;
using Vrms.Common.Models.Identity.License;
using Vrms.Common.Models.Identity.Organization;
using Vrms.Licence.Domain.Interface;
using Vrms.Licence.Domain.Interface.Licence;

namespace Vrms.Licence.Application.Features.License.Query;

public class LicenceQuery : IRequest<Result>
{
    public string? SearchColumn { get; init; }="all";
    public string? SearchValue { get; init; }
    public string? SortColumn { get; init; }
    public string? SortOrder { get; init; }
    public string? Fields { get; init; }
    public int PageNumber { get; init; } = 1;
    public int PageSize { get; init; } = 10;

    internal class LicenceQueryHandler(
        ILicenceIdentityRepository licenceIdentityRepository,
        IMapper mapper,
        IHub sentryHub,
        IMongoIdentityDbSessionService mongoDbSessionService
    )
        : IRequestHandler<LicenceQuery, Result>
    {
        private readonly IMapper _mapper = mapper;

        public async Task<Result> Handle(LicenceQuery request, CancellationToken cancellationToken)
        {
            var tableLicenceRequest = new TableLicenceRequest()
            {
                SearchColumn = request.SearchColumn,
                SearchValue = request.SearchValue,
                SortColumn = request.SortColumn,
                SortOrder = request.SortOrder,
                Fields = request.Fields,
                PageNumber = request.PageNumber,
                PageSize = request.PageSize
            };
            var result = licenceIdentityRepository.TableDetail(tableLicenceRequest, cancellationToken);
            return await result;
        }
    }
}