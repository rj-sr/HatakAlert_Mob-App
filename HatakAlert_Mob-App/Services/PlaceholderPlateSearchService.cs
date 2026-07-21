using System.Text.RegularExpressions;
using HatakAlert_Mob_App.Models;

namespace HatakAlert_Mob_App.Services;

public sealed partial class PlaceholderPlateSearchService : IPlateSearchService
{
    public async Task<PlateSearchResult> SearchAsync(
        string plateNumber,
        CancellationToken cancellationToken = default)
    {
        // TODO API: Replace with GET /vehicles/search?plate={plateNumber}.
        // The endpoint should return one of: success, invalid, or noRecord.
        await Task.Delay(1500, cancellationToken);

        var normalized = plateNumber.Trim().ToUpperInvariant();
        if (!ValidPlatePattern().IsMatch(normalized))
            return new PlateSearchResult(PlateSearchStatus.Invalid, normalized);

        // Placeholder preview: plates beginning with INTP show the no-record design.
        if (normalized.StartsWith("INTP", StringComparison.Ordinal))
            return new PlateSearchResult(PlateSearchStatus.NoRecord, normalized);

        return new PlateSearchResult(
            PlateSearchStatus.Success,
            normalized,
            "placeholder-tow-record-id",
            "Toyota Vios 2022 - Silver",
            "July 21, 2026, 10:45 AM",
            "Awaiting Payment");
    }

    [GeneratedRegex("^[A-Z]{3,4}[ -]?[0-9]{3,4}$")]
    private static partial Regex ValidPlatePattern();
}
