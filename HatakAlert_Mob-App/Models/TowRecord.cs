namespace HatakAlert_Mob_App.Models;

public sealed record TowRecord(
    string Id,
    string PlateNumber,
    string VehicleDescription,
    string PaymentStatus,
    decimal AmountDue,
    string Violation,
    string TowedOn,
    string TowLocation,
    string ImpoundFacility,
    string ReferenceNumber,
    IReadOnlyList<RecoveryChecklistItem> RecoveryChecklist,
    TowMapLocation MapLocation);

public sealed record RecoveryChecklistItem(
    string Question,
    string Answer,
    bool IsComplete)
{
    public string IconText => IsComplete ? "✓" : "◷";
    public Color AccentColor => IsComplete ? Color.FromArgb("#12B83F") : Color.FromArgb("#AFC6FF");
}

public sealed record TowMapLocation(
    double Latitude,
    double Longitude,
    string Name,
    string Hours,
    string Address,
    string PhoneNumber);
