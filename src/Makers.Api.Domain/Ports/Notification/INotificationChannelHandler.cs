using Makers.Api.Domain.Entities.Notification;

namespace Makers.Api.Domain.Ports.Notification;

public interface INotificationChannelHandler
{
    NotificationChannel Channel { get; }
    Task<UserNotification> SendAsync(NotificationDispatchRequest request, CancellationToken cancellationToken);
}
