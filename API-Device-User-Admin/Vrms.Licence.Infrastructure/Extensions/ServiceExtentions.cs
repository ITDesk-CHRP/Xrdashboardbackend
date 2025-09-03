using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Vrms.Licence.Domain.Interface;
using Vrms.Licence.Domain.Interface.DeviceManagement;
using Vrms.Licence.Domain.Interface.FileManagement;
using Vrms.Licence.Domain.Interface.Licence;
using Vrms.Licence.Domain.Interface.Organization;
using Vrms.Licence.Domain.Interface.TrainerManagement;
using Vrms.Licence.Domain.Interface.User;
using Vrms.Licence.Infrastructure.Persistence.Context;
using Vrms.Licence.Infrastructure.Persistence.Repositories.DeviceManagement;
using Vrms.Licence.Infrastructure.Persistence.Repositories.FileManagement;
using Vrms.Licence.Infrastructure.Persistence.Repositories.Licence;
using Vrms.Licence.Infrastructure.Persistence.Repositories.Organization;
using Vrms.Licence.Infrastructure.Persistence.Repositories.TrainerManagement;
using Vrms.Licence.Infrastructure.Persistence.Repositories.User;
using Vrms.Licence.Infrastructure.Persistence.Service;

namespace Vrms.Licence.Infrastructure.Extensions;

public static class ServiceExtentions
{
    public static IServiceCollection AddPersistence(this IServiceCollection services, IConfiguration configuration)
    {
        // Register Dapper DbContext and Repositories
        services.AddScoped<IIdentityDbContext, IdentityDbContext>();
        services.AddScoped<IMongoIdentityDbSessionService, MongoIdentityDbSessionService>();
        //services.AddScoped<IMongoDbSessionService, MongoDbSessionService>();
        services.AddScoped<IRegistrationRepository, RegistrationRepository>();
        services.AddScoped<IOrganizationIdentityRepository, OrganizationIdentityRepository>();
        services.AddScoped<ILicenceIdentityRepository, LicenceIdentityRepository>();
        services.AddScoped<IFileManagementRepository, FileManagementRepository>();
        services.AddScoped<IDeviceManagementRepository, DeviceManagementRepository>();
        services.AddScoped<ITrainerManagementRepository, TrainerManagementRepository>();
        //services.AddScoped(typeof(IGenericRepository<>),typeof(GenericRepository<>));
        //qservices.AddScoped<IUnitOfWork, UnitOfWork>();
        return services;
    }
}