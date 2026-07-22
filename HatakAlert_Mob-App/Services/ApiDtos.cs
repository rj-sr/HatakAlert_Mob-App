namespace HatakAlert_Mob_App.Services;

internal sealed record VerificationApiResponse(string State);

internal sealed record HomeApiResponse(string UserName, RecentActivityApiResponse? RecentActivity);

internal sealed record RecentActivityApiResponse(
    string PlateNumber,
    string VehicleDescription,
    string Status,
    string Location,
    string ActivityDate,
    string TowRecordId);

internal sealed record PlateSearchApiResponse(
    string Status,
    string PlateNumber,
    string? TowRecordId,
    string? VehicleDescription,
    string? TowDate,
    string? PaymentStatus);

internal sealed record ChatApiResponse(string SessionId, string Reply);

internal sealed record NotificationApiResponse(
    string Id,
    string Title,
    string Message,
    string TimeAgo,
    string IconText,
    string AccentColor,
    bool IsRead,
    string? TowRecordId,
    string Destination);

internal sealed record PaymentSessionApiResponse(
    string TowRecordId,
    string TransactionId,
    Guid PaymentUuid,
    string CheckoutUrl,
    string? ReferenceNumber);
