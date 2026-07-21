using HatakAlert_Mob_App.Models;

namespace HatakAlert_Mob_App.Services;

public interface IHomeService
{
    Task<HomeDashboard> GetDashboardAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<TrackedVehicle>> GetTrackedVehiclesAsync(CancellationToken cancellationToken = default);
    Task OpenMyVehiclesAsync(CancellationToken cancellationToken = default);
    Task OpenTrackingAsync(CancellationToken cancellationToken = default);
    Task OpenActivityDetailsAsync(CancellationToken cancellationToken = default);
}
