using HatakAlert_Mob_App.Models;

namespace HatakAlert_Mob_App.Services;

public interface IPlateSearchService
{
    Task<PlateSearchResult> SearchAsync(
        string plateNumber,
        CancellationToken cancellationToken = default);

}
