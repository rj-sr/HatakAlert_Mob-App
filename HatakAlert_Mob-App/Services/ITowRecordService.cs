using HatakAlert_Mob_App.Models;

namespace HatakAlert_Mob_App.Services;

public interface ITowRecordService
{
    Task<TowRecord> GetTowRecordAsync(
        string towRecordId,
        CancellationToken cancellationToken = default);

    Task<TowMapLocation> GetMapLocationAsync(
        string towRecordId,
        CancellationToken cancellationToken = default);

    Task<TowRecordDetails> GetTowRecordDetailsAsync(
        string towRecordId,
        CancellationToken cancellationToken = default);

    Task<TowRoute> GetTowRouteAsync(
        string towRecordId,
        CancellationToken cancellationToken = default);

    Task<PhotoEvidence> GetPhotoEvidenceAsync(
        string towRecordId,
        CancellationToken cancellationToken = default);

    Task<ReleaseDetails> GetReleaseDetailsAsync(
        string towRecordId,
        CancellationToken cancellationToken = default);

    Task<VehicleStatusTracking> GetVehicleStatusAsync(
        string towRecordId,
        CancellationToken cancellationToken = default);

    Task StartPaymentAsync(
        string towRecordId,
        CancellationToken cancellationToken = default);
}
