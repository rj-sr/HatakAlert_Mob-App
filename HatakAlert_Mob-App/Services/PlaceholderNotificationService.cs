using HatakAlert_Mob_App.Models;

namespace HatakAlert_Mob_App.Services;

public sealed class PlaceholderNotificationService : INotificationService
{
    public Task<IReadOnlyList<NotificationItem>> GetNotificationsAsync(
        CancellationToken cancellationToken = default)
    {
        // TODO API: Replace with GET /notifications.
        IReadOnlyList<NotificationItem> notifications =
        [
            new()
            {
                Id = "placeholder-ready-release",
                Title = "Ready for Release",
                Message = "Your vehicle is ready for release at MMDA Compound - Bicutan. Please bring the required documents.",
                TimeAgo = "20m ago",
                IconText = "▣",
                AccentColor = Color.FromArgb("#159B39"),
                IsRead = false,
                TowRecordId = "placeholder-tow-record-id",
                Destination = NotificationDestination.ReadyForRelease
            },
            new()
            {
                Id = "placeholder-payment-received",
                Title = "Payment Received",
                Message = "Great! Your payment of ₱5,200 has been successfully received. Thank you!",
                TimeAgo = "45m ago",
                IconText = "✓",
                AccentColor = Color.FromArgb("#159B39"),
                IsRead = true,
                Destination = NotificationDestination.None
            },
            new()
            {
                Id = "placeholder-towed",
                Title = "Vehicle Towed",
                Message = "Your vehicle ABC 1234 was towed from Ayala Ave, Makati at 10:45 AM today.",
                TimeAgo = "2h ago",
                IconText = "!",
                AccentColor = Color.FromArgb("#FF1725"),
                IsRead = false
            },
            new()
            {
                Id = "placeholder-impounded",
                Title = "Vehicle Impounded",
                Message = "Your vehicle has arrived at MMDA Compound – Bicutan. Storage fees now apply.",
                TimeAgo = "3h ago",
                IconText = "!",
                AccentColor = Color.FromArgb("#F0BB00"),
                IsRead = true
            },
            new()
            {
                Id = "placeholder-payment",
                Title = "Payment Due",
                Message = "Total amount due: ₱5,200. Pay now to prevent additional storage fees.",
                TimeAgo = "45m ago",
                IconText = "—",
                AccentColor = Color.FromArgb("#F0BB00"),
                IsRead = true
            }
        ];

        return Task.FromResult(notifications);
    }

    public Task MarkAllAsReadAsync(CancellationToken cancellationToken = default)
    {
        // TODO API: Replace with PUT /notifications/read-all.
        return Task.CompletedTask;
    }
}
