using Microsoft.EntityFrameworkCore;
using Makers.Api.Domain.Entities.Notification;
using Makers.Api.Domain.Ports.Notification;
using Makers.Api.Infrastructure.DbContexts;

namespace Makers.Api.Infrastructure.Adapters.Notification;

public sealed class UserNotificationRepository(MakersDbContext context)
    : IUserNotificationRepository
{
    private readonly MakersDbContext _context = context;

    public IQueryable<UserNotification> QueryByUserId(Guid userId)
    {
        return _context.UserNotifications
            .AsNoTracking()
            .Where(x => x.UserId == userId && x.DeletedAt == null);
    }

    public Task<List<UserNotification>> ListByUserIdAsync(Guid userId, CancellationToken cancellationToken)
    {
        return _context.UserNotifications
            .AsNoTracking()
            .Where(x => x.UserId == userId && x.DeletedAt == null)
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public Task<UserNotification?> GetForUserAsync(Guid notificationId, Guid userId, CancellationToken cancellationToken)
    {
        return _context.UserNotifications
            .FirstOrDefaultAsync(
                x => x.Id == notificationId && x.UserId == userId && x.DeletedAt == null,
                cancellationToken);
    }

    public Task<int> CountUnreadAsync(Guid userId, CancellationToken cancellationToken)
    {
        return _context.UserNotifications
            .CountAsync(
                x => x.UserId == userId &&
                     x.DeletedAt == null &&
                     x.Status != NotificationStatus.Read,
                cancellationToken);
    }

    public async Task<int> MarkAllAsReadAsync(Guid userId, DateTime readAt, CancellationToken cancellationToken)
    {
        var notifications = await _context.UserNotifications
            .Where(x => x.UserId == userId && x.DeletedAt == null && x.Status != NotificationStatus.Read)
            .ToListAsync(cancellationToken);

        foreach (var notification in notifications)
        {
            notification.Status = NotificationStatus.Read;
            notification.ReadAt = readAt;
            notification.UpdatedAt = readAt;
        }

        await _context.SaveChangesAsync(cancellationToken);
        return notifications.Count;
    }
}
