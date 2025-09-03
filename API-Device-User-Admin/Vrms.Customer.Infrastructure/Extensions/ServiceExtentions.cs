using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Vrms.Customer.Domain.Interface;
using Vrms.Customer.Domain.Interface.Employee;
using Vrms.Customer.Domain.Interface.Event;
using Vrms.Customer.Domain.Interface.master;
using Vrms.Customer.Domain.Interface.ResultDetail;
using Vrms.Customer.Domain.Interface.User;
using Vrms.Customer.Infrastructure.Persistence.Context;
using Vrms.Customer.Infrastructure.Persistence.Repositories;
using Vrms.Customer.Infrastructure.Persistence.Repositories.Employee;
using Vrms.Customer.Infrastructure.Persistence.Repositories.Event;
using Vrms.Customer.Infrastructure.Persistence.Repositories.Master;
using Vrms.Customer.Infrastructure.Persistence.Repositories.ResultDetail;
using Vrms.Customer.Infrastructure.Persistence.Repositories.User;
using Vrms.Customer.Infrastructure.Persistence.Service;

namespace Vrms.Customer.Infrastructure.Extensions;

public static class ServiceExtentions
{
    public static IServiceCollection AddPersistence(this IServiceCollection services, IConfiguration configuration)
    {
        // Register Dapper DbContext and Repositories
        services.AddScoped<ITenantDataService, TenantDatabaseService>();
        var mongoConnectionString = configuration.GetConnectionString("MongoConnection");

        services.AddScoped<ICustomerDbContext, CustomerDbContext>();
        services.AddScoped<IMongoDbSessionService, MongoDbSessionService>();

         services.AddScoped<IDepartmentRepository, DepartmentRepository>();
         services.AddScoped<IDesignationRepository, DesignationRepository>();
         services.AddScoped<IRegistrationRepository, RegistrationRepository>();
         services.AddScoped<IEmployeeRepository, EmployeeRepository>();
         services.AddScoped<IEventRepository, EventRepository>();
         services.AddScoped<IResultRepository, ResultRepository>();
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