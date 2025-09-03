using MongoDB.Driver;
using Vrms.Common.Entity.System;
using Vrms.Common.Error.Result;
using Vrms.Device.Domain.DTO_s.DataSync;
using Vrms.Device.Domain.Interface;
using Vrms.Device.Domain.Interface.DataSync;
using Vrms.Device.Domain.Interface.System;

namespace Vrms.Device.Infrastructure.Persistence.Repositories.System;

public class AppConfigRepository(IDeviceDbContext context):IAppConfigRepository
{
   

    public Task<Result> GetAppConfigAsync(CancellationToken cancellationToken)
    {
        var data = context.MobileAppConfigEntity.AsQueryable().ToList();
        return  
            Task.FromResult<Result>(new Result<List<MobileAppConfigEntity>>(data, "SUCCESS", "Data Sync"));
    }
}
