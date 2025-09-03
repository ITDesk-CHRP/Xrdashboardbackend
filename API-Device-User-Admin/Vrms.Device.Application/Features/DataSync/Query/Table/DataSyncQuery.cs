using AutoMapper;
using MediatR;
using Vrms.Common.Error.Result;
using Vrms.Device.Application.Interface;
using Vrms.Device.Domain.Interface;
using Vrms.Device.Domain.Interface.DataSync;
using Vrms.Device.Domain.Interface.Employee;
using Vrms.Device.Domain.Models.master;

namespace Vrms.Device.Application.Features.DataSync.Query.Table;

public class DataSyncQuery : IRequest<Result>
{
   

    internal class TableEmployeeQueryHandler(
        IDataSyncRepository dataSyncRepository,
        IMapper mapper,
        IHub sentryHub,
        IMongoDbSessionService mongoDbSessionService,
        ISystemSessionService systemSessionService
    )
        : IRequestHandler<DataSyncQuery, Result>
    {
        private readonly IMapper _mapper = mapper;

        public Task<Result> Handle(DataSyncQuery request, CancellationToken cancellationToken)
        {
           
            var result =
                dataSyncRepository.GetPendingData( cancellationToken);
            return result;
        }
    }
}