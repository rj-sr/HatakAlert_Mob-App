namespace HatakAlert_Mob_App.Models;

public sealed record TowRecordDetails(
    string TowRecordId,
    string ReferenceNumber,
    string PlateNumber,
    string VehicleDescription,
    string PaymentStatus,
    string TowedOn,
    string Violation,
    string ViolationCode,
    string TowingOfficer,
    string TowingLocation,
    string ImpoundFacility,
    decimal TowFee,
    decimal Penalty,
    IReadOnlyList<TowProgressStep> Progress);

public sealed record TowProgressStep(string Label, bool IsComplete, bool IsCurrent)
{
    public Color AccentColor => IsComplete
        ? Color.FromArgb("#15A83A")
        : IsCurrent ? Color.FromArgb("#F0B400") : Color.FromArgb("#777777");
}

public sealed record TowRoute(
    double OriginLatitude,
    double OriginLongitude,
    string OriginName,
    string OriginAddress,
    string EstimatedTime,
    string Distance,
    TowMapLocation Destination);

public sealed record PhotoEvidence(
    string TowRecordId,
    string ReferenceNumber,
    string PlateNumber,
    string VehicleDescription,
    string PaymentStatus,
    string TowedOn,
    string CapturedOn,
    string CapturedBy,
    string TowingLocation,
    string Violation,
    IReadOnlyList<string> PhotoUrls);

public sealed record EvidencePhotoItem(string Url, bool IsSelected)
{
    public Color BorderColor => IsSelected ? Color.FromArgb("#FF1C2B") : Colors.Transparent;
    public double ImageOpacity => IsSelected ? 1 : 0.9;
}
