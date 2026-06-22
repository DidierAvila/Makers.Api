using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Makers.Api.Domain.Entities.Authentication;
using Makers.Api.Domain.Entities.Loans;
using Makers.Api.Domain.Entities.Notification;
using Makers.Api.Domain.Ports;
using Makers.Api.Domain.Ports.Authentication;
using Makers.Api.Domain.Ports.Loans;
using Makers.Api.Domain.Ports.Notification;
using Makers.Api.Infrastructure.Adapters;
using Makers.Api.Infrastructure.Adapters.Authentication;
using Makers.Api.Infrastructure.Adapters.Loans;
using Makers.Api.Infrastructure.Adapters.Notification;
using Makers.Api.Infrastructure.DbContexts;

namespace Makers.Api.Infrastructure;

public static class InfrastructureDependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        // Configurar DbContext usando el DataSource con enums mapeados
        services.AddDbContext<MakersDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("DefaultConnection"), npgsqlOptions =>
            {
                npgsqlOptions.MapEnum<UserStatus>("user_status", "authentication");
                npgsqlOptions.CommandTimeout(120); // 2 minutos timeout para comandos
                npgsqlOptions.EnableRetryOnFailure(
                    maxRetryCount: 3,
                    maxRetryDelay: TimeSpan.FromSeconds(30),
                    errorCodesToAdd: null);
            })
            .EnableServiceProviderCaching(false)
            .EnableSensitiveDataLogging(configuration.GetValue<bool>("EnableSensitiveDataLogging")));

        // Repositories
        services.AddScoped<IRepositoryBase<User>, RepositoryBase<User>>();
        services.AddScoped<IRepositoryBase<UserType>, RepositoryBase<UserType>>();
        services.AddScoped<IRepositoryBase<Session>, RepositoryBase<Session>>();
        services.AddScoped<IRepositoryBase<Role>, RepositoryBase<Role>>();
        services.AddScoped<IRepositoryBase<Permission>, RepositoryBase<Permission>>();
        services.AddScoped<IRepositoryBase<UserRole>, RepositoryBase<UserRole>>();
        services.AddScoped<IRepositoryBase<RolePermission>, RepositoryBase<RolePermission>>();
        services.AddScoped<IRepositoryBase<UserNotification>, RepositoryBase<UserNotification>>();
        services.AddScoped<IRepositoryBase<Loan>, RepositoryBase<Loan>>();
        services.AddScoped<IMenuRepository, MenuRepository>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IUserRoleRepository, UserRoleRepository>();
        services.AddScoped<IPermissionRepository, PermissionRepository>();
        services.AddScoped<IRoleRepository, RoleRepository>();
        services.AddScoped<IRolePermissionRepository, RolePermissionRepository>();
        services.AddScoped<ILoanRepository, LoanRepository>();
        services.AddScoped<IUserNotificationRepository, UserNotificationRepository>();
        services.AddScoped<INotificationChannelHandler, InAppNotificationChannelHandler>();

        return services;
    }
}
