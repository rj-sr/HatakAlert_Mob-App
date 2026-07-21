using HatakAlert_Mob_App.Models;

namespace HatakAlert_Mob_App.Services;

public sealed class PlaceholderHomeService : IHomeService
{
    public Task<HomeDashboard> GetDashboardAsync(CancellationToken cancellationToken = default)
    {
        // TODO API: Replace with GET /home/dashboard.
        var dashboard = new HomeDashboard(
            "Juan Dela Cruz",
            new RecentActivity(
                "ABC 123",
                "Toyota Vios 2022 - Silver",
                "Awaiting Payment",
                "Ayala Makati Ave.",
                "Today"));

        return Task.FromResult(dashboard);
    }

    public Task SearchPlateAsync(string plateNumber, CancellationToken cancellationToken = default)
    {
        // TODO API: Replace with GET /vehicles/search?plate={plateNumber}.
        return Task.CompletedTask;
    }

    public Task AskHatakAiAsync(string message, CancellationToken cancellationToken = default)
    {
        // TODO API: Replace with POST /assistant/query.
        return Task.CompletedTask;
    }

    public Task OpenMyVehiclesAsync(CancellationToken cancellationToken = default)
    {
        // TODO API: Replace with GET /vehicles/mine.
        return Task.CompletedTask;
    }

    public Task OpenTrackingAsync(CancellationToken cancellationToken = default)
    {
        // TODO API: Replace with GET /towing/status.
        return Task.CompletedTask;
    }

    public Task OpenNotificationsAsync(CancellationToken cancellationToken = default)
    {
        // TODO API: Replace with GET /notifications.
        return Task.CompletedTask;
    }

    public Task OpenActivityDetailsAsync(CancellationToken cancellationToken = default)
    {
        // TODO API: Replace with GET /activities/{activityId}.
        return Task.CompletedTask;
    }
}
