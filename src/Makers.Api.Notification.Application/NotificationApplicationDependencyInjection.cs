using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Makers.Api.Domain.Ports.Notification;
using Makers.Api.Infrastructure;
using Makers.Api.Notification.Application.Services;
using Makers.Api.Notification.Application.UseCases.Notifications.Commands;
using Makers.Api.Notification.Application.UseCases.Notifications.Queries;

namespace Makers.Api.Notification.Application;

public static class NotificationApplicationDependencyInjection
{
    public static IServiceCollection AddNotificationApplication(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<INotificationDispatcher, NotificationDispatcher>();

        services.AddScoped<CreateInAppNotification>();
        services.AddScoped<MarkNotificationAsRead>();
        services.AddScoped<MarkAllNotificationsAsRead>();
        services.AddScoped<GetUserNotifications>();
        services.AddScoped<GetUnreadNotificationsCount>();

        services.AddInfrastructure(configuration);

        return services;
    }
}
