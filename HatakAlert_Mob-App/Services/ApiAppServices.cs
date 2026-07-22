using HatakAlert_Mob_App.Models;

namespace HatakAlert_Mob_App.Services;

public sealed class ApiVerificationService(HatakApiClient api) : IVerificationService
{
    public async Task<VerificationState> VerifyAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await api.GetAsync<VerificationApiResponse>(
                "api/mobile/verification", cancellationToken);
            return response.State.ToLowerInvariant() switch
            {
                "success" => VerificationState.Success,
                "pending" => VerificationState.Pending,
                _ => VerificationState.Failed
            };
        }
        catch (HttpRequestException)
        {
            return VerificationState.Failed;
        }
        catch (HatakApiException)
        {
            return VerificationState.Failed;
        }
    }
}

public sealed class ApiHomeService(
    HatakApiClient api,
    INavigationService navigationService) : IHomeService
{
    private string? _latestTowRecordId;

    public async Task<HomeDashboard> GetDashboardAsync(CancellationToken cancellationToken = default)
    {
        var response = await api.GetAsync<HomeApiResponse>("api/mobile/home", cancellationToken);
        _latestTowRecordId = response.RecentActivity?.TowRecordId;
        var activity = response.RecentActivity is { } recent
            ? new RecentActivity(
                recent.PlateNumber,
                recent.VehicleDescription,
                recent.Status,
                recent.Location,
                recent.ActivityDate)
            : new RecentActivity(string.Empty, "No recent towing activity", string.Empty, string.Empty, string.Empty);

        return new HomeDashboard(response.UserName, activity);
    }

    public Task<IReadOnlyList<TrackedVehicle>> GetTrackedVehiclesAsync(CancellationToken cancellationToken = default) =>
        api.GetAsync<IReadOnlyList<TrackedVehicle>>("api/mobile/vehicles", cancellationToken);

    public Task OpenMyVehiclesAsync(CancellationToken cancellationToken = default) =>
        navigationService.GoToTrackedVehiclesAsync();

    public Task OpenTrackingAsync(CancellationToken cancellationToken = default) =>
        _latestTowRecordId is { } id
            ? navigationService.GoToVehicleStatusAsync(id)
            : navigationService.GoToTrackedVehiclesAsync();

    public Task OpenActivityDetailsAsync(CancellationToken cancellationToken = default) =>
        _latestTowRecordId is { } id
            ? navigationService.GoToTowSummaryAsync(id)
            : Task.CompletedTask;
}

public sealed class ApiPlateSearchService(HatakApiClient api) : IPlateSearchService
{
    public async Task<PlateSearchResult> SearchAsync(
        string plateNumber,
        CancellationToken cancellationToken = default)
    {
        var response = await api.GetAsync<PlateSearchApiResponse>(
            $"api/mobile/tows/search?plate={Uri.EscapeDataString(plateNumber)}",
            cancellationToken);
        var status = response.Status.ToLowerInvariant() switch
        {
            "success" => PlateSearchStatus.Success,
            "invalid" => PlateSearchStatus.Invalid,
            _ => PlateSearchStatus.NoRecord
        };

        return new PlateSearchResult(
            status,
            response.PlateNumber,
            response.TowRecordId,
            response.VehicleDescription,
            response.TowDate,
            response.PaymentStatus);
    }
}

public sealed class ApiChatService(HatakApiClient api) : IChatService
{
    public Task<string> StartConversationAsync(CancellationToken cancellationToken = default) =>
        Task.FromResult(string.Empty);

    public async Task<ChatReply> SendMessageAsync(
        string conversationId,
        string message,
        CancellationToken cancellationToken = default)
    {
        var response = await api.PostAsync<ChatApiResponse>(
            "api/Chat/ask",
            new { sessionId = conversationId, message },
            cancellationToken);
        return new ChatReply(response.Reply, SuggestedReplies(response.Reply));
    }

    private static IReadOnlyList<string> SuggestedReplies(string reply)
    {
        if (reply.Contains("plate", StringComparison.OrdinalIgnoreCase))
            return ["ABC 1234"];
        if (reply.Contains("payment", StringComparison.OrdinalIgnoreCase) ||
            reply.Contains("pay", StringComparison.OrdinalIgnoreCase))
            return ["How much do I owe?", "Where is the impound?", "Track my vehicle"];
        return ["Find My Vehicle", "Where is the impound?", "How to pay?"];
    }
}

public sealed class ApiNotificationService(HatakApiClient api) : INotificationService
{
    public async Task<IReadOnlyList<NotificationItem>> GetNotificationsAsync(
        CancellationToken cancellationToken = default)
    {
        var records = await api.GetAsync<IReadOnlyList<NotificationApiResponse>>(
            "api/mobile/notifications", cancellationToken);
        return records.Select(record => new NotificationItem
        {
            Id = record.Id,
            Title = record.Title,
            Message = record.Message,
            TimeAgo = record.TimeAgo,
            IconText = record.IconText,
            AccentColor = Color.FromArgb(record.AccentColor),
            IsRead = record.IsRead,
            TowRecordId = record.TowRecordId,
            Destination = record.Destination.Equals("readyForRelease", StringComparison.OrdinalIgnoreCase)
                ? NotificationDestination.ReadyForRelease
                : NotificationDestination.None
        }).ToArray();
    }

    public Task MarkAllAsReadAsync(CancellationToken cancellationToken = default) =>
        api.PutAsync("api/mobile/notifications/read-all", cancellationToken);
}
