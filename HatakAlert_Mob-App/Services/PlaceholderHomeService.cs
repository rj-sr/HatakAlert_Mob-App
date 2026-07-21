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

    public Task OpenMyVehiclesAsync(CancellationToken cancellationToken = default)
    {
        // TODO API: Replace with GET /vehicles/mine.
        return Task.CompletedTask;
    }

    public Task<IReadOnlyList<TrackedVehicle>> GetTrackedVehiclesAsync(CancellationToken cancellationToken = default)
    {
        // TODO API: Replace with GET /vehicles/mine/tow-status.
        IReadOnlyList<TrackedVehicle> vehicles =
        [
            new(
                "placeholder-tow-record-id",
                "ABC 1234",
                "2022 Toyota Vios · Silver",
                "AWAITING PAYMENT",
                "MMDA Compound - Bicutan",
                "Towed on Jul 21, 2026 · 10:45 AM",
                "Reference No.: HTLK-2026-471829"),
            new(
                "placeholder-tow-record-id-2",
                "DEF 5678",
                "2023 Toyota Vios · Silver",
                "IMPOUNDED",
                "MMDA Compound - Bicutan",
                "Towed on Jun 25, 2026 · 10:45 AM",
                "Reference No.: HTLK-2026-481021")
        ];

        return Task.FromResult(vehicles);
    }

    public Task OpenTrackingAsync(CancellationToken cancellationToken = default)
    {
        // TODO API: Replace with GET /towing/status.
        return Task.CompletedTask;
    }

    public Task OpenActivityDetailsAsync(CancellationToken cancellationToken = default)
    {
        // TODO API: Replace with GET /activities/{activityId}.
        return Task.CompletedTask;
    }
}
