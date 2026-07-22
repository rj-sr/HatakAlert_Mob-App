using Microsoft.Extensions.DependencyInjection;
using HatakAlert_Mob_App.Views;
using HatakAlert_Mob_App.Models;
using HatakAlert_Mob_App.ViewModels;

namespace HatakAlert_Mob_App.Services;

public sealed class NavigationService(IServiceProvider services) : INavigationService
{
    public async Task GoToVerificationAsync()
    {
        if (GetNavigation() is { } navigation)
            await navigation.PushAsync(services.GetRequiredService<MainPage>());
    }

    public async Task GoToQrScannerAsync(Action<string> onScanned)
    {
        var page = services.GetRequiredService<QrScannerPage>();
        page.Initialize(onScanned);
        if (GetNavigation() is { } navigation)
            await navigation.PushAsync(page);
    }

    public async Task GoToHomeAsync()
    {
        var navigation = Application.Current?.Windows.FirstOrDefault()?.Page?.Navigation;
        if (navigation is null)
            return;

        await navigation.PushAsync(services.GetRequiredService<HomePage>());
    }

    public async Task GoToChatAsync()
    {
        var navigation = GetNavigation();
        if (navigation is not null)
            await navigation.PushAsync(services.GetRequiredService<ChatPage>());
    }

    public async Task GoToSearchPlateAsync()
    {
        var navigation = GetNavigation();
        if (navigation is not null)
            await navigation.PushAsync(services.GetRequiredService<SearchPlatePage>());
    }

    public async Task GoToNotificationsAsync()
    {
        var navigation = GetNavigation();
        if (navigation is not null)
            await navigation.PushAsync(services.GetRequiredService<NotificationsPage>());
    }

    public async Task GoToTowSummaryAsync(string towRecordId)
    {
        var navigation = GetNavigation();
        if (navigation is null)
            return;

        var page = services.GetRequiredService<TowSummaryPage>();
        if (page.BindingContext is TowSummaryViewModel viewModel)
            await viewModel.InitializeAsync(towRecordId);
        await navigation.PushAsync(page);
    }

    public async Task GoToMapAsync(TowMapLocation location)
    {
        var navigation = GetNavigation();
        if (navigation is null)
            return;

        var page = services.GetRequiredService<MapPage>();
        if (page.BindingContext is MapViewModel viewModel)
            viewModel.Initialize(location);
        await navigation.PushAsync(page);
    }

    public async Task GoToTowRecordDetailsAsync(string towRecordId)
    {
        var page = services.GetRequiredService<TowRecordDetailsPage>();
        if (page.BindingContext is TowRecordDetailsViewModel vm) await vm.InitializeAsync(towRecordId);
        if (GetNavigation() is { } navigation) await navigation.PushAsync(page);
    }

    public async Task GoToImpoundLocationAsync(string towRecordId)
    {
        var page = services.GetRequiredService<ImpoundLocationPage>();
        if (page.BindingContext is ImpoundLocationViewModel vm) await vm.InitializeAsync(towRecordId);
        if (GetNavigation() is { } navigation) await navigation.PushAsync(page);
    }

    public async Task GoToPhotoEvidenceAsync(string towRecordId)
    {
        var page = services.GetRequiredService<PhotoEvidencePage>();
        if (page.BindingContext is PhotoEvidenceViewModel vm) await vm.InitializeAsync(towRecordId);
        if (GetNavigation() is { } navigation) await navigation.PushAsync(page);
    }

    public async Task GoToReadyForReleaseAsync(string towRecordId)
    {
        var page = services.GetRequiredService<ReadyForReleasePage>();
        if (page.BindingContext is ReadyForReleaseViewModel vm) await vm.InitializeAsync(towRecordId);
        if (GetNavigation() is { } navigation) await navigation.PushAsync(page);
    }

    public async Task GoToPaymentAsync(string towRecordId)
    {
        var page = services.GetRequiredService<PaymentPage>();
        if (page.BindingContext is PaymentViewModel vm) await vm.InitializeAsync(towRecordId);
        if (GetNavigation() is { } navigation) await navigation.PushAsync(page);
    }

    public async Task GoToProcessingPaymentAsync(string towRecordId, string paymentMethodId)
    {
        var page = services.GetRequiredService<ProcessingPaymentPage>();
        if (GetNavigation() is not { } navigation) return;

        await navigation.PushAsync(page);
        if (page.BindingContext is ProcessingPaymentViewModel vm)
            await vm.InitializeAsync(towRecordId, paymentMethodId);
    }

    public async Task GoToPaymentResultAsync(PaymentResult result)
    {
        var page = services.GetRequiredService<PaymentResultPage>();
        if (page.BindingContext is PaymentResultViewModel vm) vm.Initialize(result);
        if (GetNavigation() is { } navigation) await navigation.PushAsync(page);
    }

    public async Task GoToVehicleStatusAsync(string towRecordId)
    {
        var page = services.GetRequiredService<VehicleStatusTrackingPage>();
        if (page.BindingContext is VehicleStatusTrackingViewModel vm)
            await vm.InitializeAsync(towRecordId);
        if (GetNavigation() is { } navigation)
            await navigation.PushAsync(page);
    }

    public async Task GoToTrackedVehiclesAsync()
    {
        var page = services.GetRequiredService<TrackedVehiclesPage>();
        if (page.BindingContext is TrackedVehiclesViewModel vm)
            await vm.InitializeAsync();
        if (GetNavigation() is { } navigation)
            await navigation.PushAsync(page);
    }

    public Task ReturnToPaymentAsync() => PopUntilAsync<PaymentPage>();

    public Task ReturnToHomeAsync() => PopUntilAsync<HomePage>();

    private static async Task PopUntilAsync<TPage>() where TPage : Page
    {
        var navigation = GetNavigation();
        if (navigation is null) return;
        while (navigation.NavigationStack.Count > 1 && navigation.NavigationStack.Last() is not TPage)
            await navigation.PopAsync(false);
    }

    public async Task GoBackAsync()
    {
        var navigation = GetNavigation();
        if (navigation?.NavigationStack.Count > 1)
            await navigation.PopAsync();
    }

    private static INavigation? GetNavigation() =>
        Application.Current?.Windows.FirstOrDefault()?.Page?.Navigation;
}
