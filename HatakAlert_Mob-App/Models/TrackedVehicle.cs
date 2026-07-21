namespace HatakAlert_Mob_App.Models;

public sealed record TrackedVehicle(
    string TowRecordId,
    string PlateNumber,
    string VehicleDescription,
    string Status,
    string ImpoundFacility,
    string TowedOn,
    string ReferenceNumber)
{
    public Color StatusBackground => Status.Equals("IMPOUNDED", StringComparison.OrdinalIgnoreCase)
        ? Color.FromArgb("#B8CBFF")
        : Color.FromArgb("#F8D21C");

    public Color StatusTextColor => Status.Equals("IMPOUNDED", StringComparison.OrdinalIgnoreCase)
        ? Color.FromArgb("#315EC4")
        : Color.FromArgb("#8B7300");
}
