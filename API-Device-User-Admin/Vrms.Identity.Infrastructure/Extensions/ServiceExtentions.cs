
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Vrms.Identity.Domain.Interface;
using Vrms.Identity.Domain.Interface.User;
using Vrms.Identity.Infrastructure.Persistence.Context;
using Vrms.Identity.Infrastructure.Persistence.Repositories.User;
using Vrms.Identity.Infrastructure.Persistence.Service;

namespace Vrms.Identity.Infrastructure.Extensions;

public static class ServiceExtentions
{
    public static IServiceCollection AddPersistence(this IServiceCollection services, IConfiguration configuration)
    {
        // Register Dapper DbContext and Repositories
        services.AddScoped<IIdentityDbContext, IdentityDbContext>();
        services.AddScoped<IMongoIdentityDbSessionService, MongoIdentityDbSessionService>();
        //services.AddScoped<IMongoDbSessionService, MongoDbSessionService>();
        services.AddScoped<IRegistrationRepository, RegistrationRepository>();
        // services.AddScoped<IOrganizatioIdentityRepository, OrganizatioIdentityRepository>();
        // services.AddScoped<ILicenceIdentityRepository, LicenceIdentityRepository>();
        //services.AddScoped(typeof(IGenericRepository<>),typeof(GenericRepository<>));
        //qservices.AddScoped<IUnitOfWork, UnitOfWork>();
        return services;
    }
}