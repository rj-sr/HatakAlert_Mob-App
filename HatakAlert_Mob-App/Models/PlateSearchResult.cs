namespace HatakAlert_Mob_App.Models;

public enum PlateSearchStatus
{
    Success,
    Invalid,
    NoRecord
}

public sealed record PlateSearchResult(
    PlateSearchStatus Status,
    string PlateNumber,
    string? TowRecordId = null,
    string? VehicleDescription = null,
    string? TowDate = null,
    string? PaymentStatus = null);
