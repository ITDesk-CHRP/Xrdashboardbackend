using Avinyacrm.GlobalData.Domain.Interface;
using Avinyacrm.GlobalData.Infrastructure.Persistence.Context;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Vrms.GlobalData.Domain.Interface.Area.PanNo;
using Vrms.GlobalData.Domain.Interface.File;
using Vrms.GlobalData.Infrastructure.Persistence.Repositories.Area.PanNo;
using Vrms.GlobalData.Infrastructure.Persistence.Repositories.File;

namespace Avinyacrm.GlobalData.Infrastructure.Extensions;

public static class ServiceExtentions
{
    public static IServiceCollection AddPersistence(this IServiceCollection services, IConfiguration configuration)
    {
        // Register Dapper DbContext and Repositories
        // services.AddScoped<ITenantDataService, TenantDatabaseService>();
        var mongoConnectionString = configuration.GetConnectionString("MongoConnection");

        services.AddScoped<IGlobalDbContext, GlobalDbContext>();
        // services.AddScoped<IMongoDbSessionService, MongoDbSessionService>();

        services.AddScoped<IPincodeRepository, PincodeRepository>();
        services.AddScoped<IDocumentTypeRepository, DocumentTypeRepository>();

        //services.AddScoped(typeof(IGenericRepository<>),typeof(GenericRepository<>));
        //qservices.AddScoped<IUnitOfWork, UnitOfWork>();
        return services;
    }
}