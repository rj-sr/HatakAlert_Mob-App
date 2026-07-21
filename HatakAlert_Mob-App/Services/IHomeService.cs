using HatakAlert_Mob_App.Models;

namespace HatakAlert_Mob_App.Services;

public interface IHomeService
{
    Task<HomeDashboard> GetDashboardAsync(CancellationToken cancellationToken = default);
    Task SearchPlateAsync(string plateNumber, CancellationToken cancellationToken = default);
    Task AskHatakAiAsync(string message, CancellationToken cancellationToken = default);
    Task OpenMyVehiclesAsync(CancellationToken cancellationToken = default);
    Task OpenTrackingAsync(CancellationToken cancellationToken = default);
    Task OpenNotificationsAsync(CancellationToken cancellationToken = default);
    Task OpenActivityDetailsAsync(CancellationToken cancellationToken = default);
}
