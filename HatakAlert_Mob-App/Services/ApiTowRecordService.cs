using HatakAlert_Mob_App.Models;

namespace HatakAlert_Mob_App.Services;

public sealed class ApiTowRecordService(HatakApiClient api) : ITowRecordService
{
    public Task<TowRecord> GetTowRecordAsync(string towRecordId, CancellationToken cancellationToken = default) =>
        api.GetAsync<TowRecord>($"api/mobile/tows/{Encode(towRecordId)}/summary", cancellationToken);

    public Task<TowMapLocation> GetMapLocationAsync(string towRecordId, CancellationToken cancellationToken = default) =>
        api.GetAsync<TowMapLocation>($"api/mobile/tows/{Encode(towRecordId)}/map", cancellationToken);

    public Task<TowRecordDetails> GetTowRecordDetailsAsync(string towRecordId, CancellationToken cancellationToken = default) =>
        api.GetAsync<TowRecordDetails>($"api/mobile/tows/{Encode(towRecordId)}/details", cancellationToken);

    public Task<TowRoute> GetTowRouteAsync(string towRecordId, CancellationToken cancellationToken = default) =>
        api.GetAsync<TowRoute>($"api/mobile/tows/{Encode(towRecordId)}/route", cancellationToken);

    public Task<PhotoEvidence> GetPhotoEvidenceAsync(string towRecordId, CancellationToken cancellationToken = default) =>
        api.GetAsync<PhotoEvidence>($"api/mobile/tows/{Encode(towRecordId)}/evidence", cancellationToken);

    public Task<ReleaseDetails> GetReleaseDetailsAsync(string towRecordId, CancellationToken cancellationToken = default) =>
        api.GetAsync<ReleaseDetails>($"api/mobile/tows/{Encode(towRecordId)}/release-details", cancellationToken);

    public Task<VehicleStatusTracking> GetVehicleStatusAsync(string towRecordId, CancellationToken cancellationToken = default) =>
        api.GetAsync<VehicleStatusTracking>($"api/mobile/tows/{Encode(towRecordId)}/status-history", cancellationToken);

    public Task StartPaymentAsync(string towRecordId, CancellationToken cancellationToken = default) =>
        Task.CompletedTask;

    private static string Encode(string value) => Uri.EscapeDataString(value);
}
