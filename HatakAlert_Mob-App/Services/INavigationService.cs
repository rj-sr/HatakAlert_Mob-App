using HatakAlert_Mob_App.Models;

namespace HatakAlert_Mob_App.Services;

public interface INavigationService
{
    Task GoToVerificationAsync();
    Task GoToQrScannerAsync(Action<string> onScanned);
    Task GoToHomeAsync();
    Task GoToChatAsync();
    Task GoToSearchPlateAsync();
    Task GoToNotificationsAsync();
    Task GoToTowSummaryAsync(string towRecordId);
    Task GoToMapAsync(TowMapLocation location);
    Task GoToTowRecordDetailsAsync(string towRecordId);
    Task GoToImpoundLocationAsync(string towRecordId);
    Task GoToPhotoEvidenceAsync(string towRecordId);
    Task GoToReadyForReleaseAsync(string towRecordId);
    Task GoToPaymentAsync(string towRecordId);
    Task GoToProcessingPaymentAsync(string towRecordId, string paymentMethodId);
    Task GoToPaymentResultAsync(PaymentResult result);
    Task GoToVehicleStatusAsync(string towRecordId);
    Task GoToTrackedVehiclesAsync();
    Task ReturnToPaymentAsync();
    Task ReturnToHomeAsync();
    Task GoBackAsync();
}
