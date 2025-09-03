// using AutoMapper;
// using MediatR;
// using Vrms.Common.Error.Result;
// using Vrms.Licence.Domain.Interface;
// using Vrms.Licence.Domain.Interface.DeviceManagement;
// using Vrms.Licence.Domain.Interface.Organization;
// using Vrms.Licence.Domain.Models.Request;
//
// namespace Vrms.Licence.Application.Features.DeviceManagement.Query;
//
// public class DeviceManagementQuery : IRequest<Result>
// {
//     public string? SearchColumn { get; init; }="all";
//     public string? SearchValue { get; init; }
//     public string? SortColumn { get; init; }
//     public string? SortOrder { get; init; }
//     public string? Fields { get; init; }
//     public int PageNumber { get; init; } = 1;
//     public int PageSize { get; init; } = 10;
//     public string? OrganizationId { get; init; }
//
//     internal class DeviceManagementQueryHandler(
//         IDeviceManagementRepository deviceManagementRepository,
//         IMapper mapper,
//         IHub sentryHub,
//         IMongoIdentityDbSessionService mongoDbSessionService
//     )
//         : IRequestHandler<DeviceManagementQuery, Result>
//     {
//         private readonly IMapper _mapper = mapper;
//
//         public async Task<Result> Handle(DeviceManagementQuery request, CancellationToken cancellationToken)
//         {
//             var tableOrganizationRequest = new TableDeviceManagementRequest()
//             {
//                 SearchColumn = request.SearchColumn,
//                 SearchValue = request.SearchValue,
//                 SortColumn = request.SortColumn,
//                 SortOrder = request.SortOrder,
//                 Fields = request.Fields,
//                 PageNumber = request.PageNumber,
//                 PageSize = request.PageSize,
//                 OrganizationId = request.OrganizationId,
//             };
//             var result = deviceManagementRepository.TableDetail(tableOrganizationRequest, cancellationToken);
//             return await result;
//         }
//     }
// }