using MongoDB.Driver;
using Vrms.Common.Error.Result;
using Vrms.Device.Domain.DTO_s.DataSync;
using Vrms.Device.Domain.Interface;
using Vrms.Device.Domain.Interface.DataSync;

namespace Vrms.Device.Infrastructure.Persistence.Repositories.DataSync;

public class DataSyncRepository(IDeviceDbContext context):IDataSyncRepository
{
    public Task<Result> GetPendingData(CancellationToken cancellationToken)
    {
        var data = context.DataSyncEntity.AsQueryable().Where(x => x.SyncStatus == "PENDING").Select(x =>
            new DataSyncDto
            {

                SyncMode = x.SyncMode,
                SyncTableName = x.SyncTableName,
                SyncData = x.SyncData,
                SyncType = x.SyncType,
                SyncStatus = x.SyncStatus,
                SyncRequest = x.SyncRequest,
            }).ToList();
        return  
            Task.FromResult<Result>(new Result<List<DataSyncDto>>(data, "SUCCESS", "Data Sync"));
        
    }
       
    }
