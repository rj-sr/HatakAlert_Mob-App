namespace HatakAlert_Mob_App.Models;

public sealed record VehicleStatusTracking(
    string TowRecordId,
    string ReferenceNumber,
    string PlateNumber,
    string VehicleDescription,
    string Status,
    string TowedOn,
    IReadOnlyList<VehicleStatusStep> Steps);

public sealed record VehicleStatusStep(
    string Title,
    string Description,
    string Timestamp,
    bool IsComplete,
    bool IsCurrent,
    bool HasConnector)
{
    public Color AccentColor => IsComplete
        ? Color.FromArgb("#159B36")
        : IsCurrent ? Color.FromArgb("#F5A400") : Color.FromArgb("#6E7174");

    public Color IndicatorBackground => IsComplete
        ? Color.FromArgb("#159B36")
        : Colors.White;

    public string IndicatorText => IsComplete ? "\u2713" : string.Empty;
    public string DisplayTimestamp => IsCurrent ? "Current" : Timestamp;
}
