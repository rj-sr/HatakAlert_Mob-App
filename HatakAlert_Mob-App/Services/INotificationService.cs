using HatakAlert_Mob_App.Models;

namespace HatakAlert_Mob_App.Services;

public interface INotificationService
{
    Task<IReadOnlyList<NotificationItem>> GetNotificationsAsync(
        CancellationToken cancellationToken = default);

    Task MarkAllAsReadAsync(CancellationToken cancellationToken = default);
}
