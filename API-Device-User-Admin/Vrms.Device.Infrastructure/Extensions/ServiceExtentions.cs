using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Vrms.Device.Domain.Interface;
using Vrms.Device.Domain.Interface.DataSync;
using Vrms.Device.Domain.Interface.Employee;
using Vrms.Device.Domain.Interface.Event;
using Vrms.Device.Domain.Interface.master;
using Vrms.Device.Domain.Interface.System;
using Vrms.Device.Domain.Interface.User;
using Vrms.Device.Infrastructure.Persistence.Context;
using Vrms.Device.Infrastructure.Persistence.Repositories;
using Vrms.Device.Infrastructure.Persistence.Repositories.DataSync;
using Vrms.Device.Infrastructure.Persistence.Repositories.Employee;
using Vrms.Device.Infrastructure.Persistence.Repositories.Event;
using Vrms.Device.Infrastructure.Persistence.Repositories.Master;
using Vrms.Device.Infrastructure.Persistence.Repositories.System;
using Vrms.Device.Infrastructure.Persistence.Repositories.User;
using Vrms.Device.Infrastructure.Persistence.Service;

namespace Vrms.Device.Infrastructure.Extensions;

public static class ServiceExtentions
{
    public static IServiceCollection AddPersistence(this IServiceCollection services, IConfiguration configuration)
    {
        // Register Dapper DbContext and Repositories
        services.AddScoped<ITenantDataService, TenantDatabaseService>();
        var mongoConnectionString = configuration.GetConnectionString("MongoConnection");

        services.AddScoped<IDeviceDbContext, DeviceDbContext>();
        services.AddScoped<IMongoDbSessionService, MongoDbSessionService>();

        services.AddScoped<IRegistrationRepository, RegistrationRepository>();
        services.AddScoped<IEmployeeRepository, EmployeeRepository>();
        services.AddScoped<IDataSyncRepository, DataSyncRepository>();
        services.AddScoped<IDepartmentRepository, DepartmentRepository>();
        services.AddScoped<IDesignationRepository, DesignationRepository>();
        services.AddScoped<IAppConfigRepository, AppConfigRepository>();
        services.AddScoped<IEventRepository, EventRepository>();
        // services.AddScoped<IProductTypeRepository, ProductTypeRepository>();
        // services.AddScoped<IProductUnitRepository, ProductUnitRepository>();
        // services.AddScoped<IProductGroupRepository, ProductGroupRepository>();
        // services.AddScoped<IProductStatusRepository, ProductStatusRepository>();
        // services.AddScoped<IProductHsnRepository, ProductHsnRepository>();
        // services.AddScoped<IBrandRepository, BrandRepository>();
        // services.AddScoped<IManufacturerRepository, ManufacturerRepository>();
        // services.AddScoped<IProductRepository, ProductRepository>();

        //services.AddScoped(typeof(IGenericRepository<>),typeof(GenericRepository<>));
        //qservices.AddScoped<IUnitOfWork, UnitOfWork>();
        return services;
    }
}