namespace HatakAlert_Mob_App.Models;

public sealed record ReleaseDetails(
    string TowRecordId,
    string ReferenceNumber,
    string FacilityName,
    string FacilityAddress,
    string OperatingDays,
    string OperatingHours,
    TowMapLocation MapLocation,
    IReadOnlyList<ReleaseRequirement> Requirements);

public sealed record ReleaseRequirement(string Title, string Description);
