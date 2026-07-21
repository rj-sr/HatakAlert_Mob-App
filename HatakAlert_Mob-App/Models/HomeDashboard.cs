namespace HatakAlert_Mob_App.Models;

public sealed record HomeDashboard(
    string UserName,
    RecentActivity RecentActivity);

public sealed record RecentActivity(
    string PlateNumber,
    string VehicleDescription,
    string Status,
    string Location,
    string ActivityDate);
