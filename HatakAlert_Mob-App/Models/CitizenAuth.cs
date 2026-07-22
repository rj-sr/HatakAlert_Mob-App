namespace HatakAlert_Mob_App.Models;

public sealed record CitizenAuthResponse(
    string SessionToken,
    DateTime ExpiresAtUtc,
    string DisplayName,
    string PlateNumber,
    bool IdentityVerified);
