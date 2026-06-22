using Makers.Api.Domain.Entities.Notification;

namespace Makers.Api.Domain.Ports.Notification;

public interface INotificationDispatcher
{
    Task<UserNotification> DispatchAsync(NotificationDispatchRequest request, CancellationToken cancellationToken);
}
