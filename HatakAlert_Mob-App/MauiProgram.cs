using HatakAlert_Mob_App.Services;
using HatakAlert_Mob_App.ViewModels;
using HatakAlert_Mob_App.Views;
using Microsoft.Extensions.Logging;
using HatakAlert_Mob_App.Helpers;
using Maui.GoogleMaps.Hosting;

namespace HatakAlert_Mob_App;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

#if ANDROID
        builder.UseGoogleMaps();
#elif IOS
        builder.UseGoogleMaps(Variables.GOOGLE_MAPS_IOS_API_KEY);
#endif

        builder.Services.AddSingleton<IVerificationService, PlaceholderVerificationService>();
        builder.Services.AddSingleton<IHomeService, PlaceholderHomeService>();
        builder.Services.AddSingleton<IChatService, PlaceholderChatService>();
        builder.Services.AddSingleton<IPlateSearchService, PlaceholderPlateSearchService>();
        builder.Services.AddSingleton<INotificationService, PlaceholderNotificationService>();
        builder.Services.AddSingleton<ITowRecordService, PlaceholderTowRecordService>();
        builder.Services.AddSingleton<IPaymentService, PlaceholderPaymentService>();
        builder.Services.AddSingleton<INavigationService, NavigationService>();
        builder.Services.AddTransient<VerificationViewModel>();
        builder.Services.AddTransient<HomeViewModel>();
        builder.Services.AddTransient<ChatViewModel>();
        builder.Services.AddTransient<SearchPlateViewModel>();
        builder.Services.AddTransient<NotificationsViewModel>();
        builder.Services.AddTransient<TowSummaryViewModel>();
        builder.Services.AddTransient<MapViewModel>();
        builder.Services.AddTransient<TowRecordDetailsViewModel>();
        builder.Services.AddTransient<ImpoundLocationViewModel>();
        builder.Services.AddTransient<PhotoEvidenceViewModel>();
        builder.Services.AddTransient<ReadyForReleaseViewModel>();
        builder.Services.AddTransient<PaymentViewModel>();
        builder.Services.AddTransient<ProcessingPaymentViewModel>();
        builder.Services.AddTransient<PaymentResultViewModel>();
        builder.Services.AddTransient<VehicleStatusTrackingViewModel>();
        builder.Services.AddTransient<TrackedVehiclesViewModel>();
        builder.Services.AddTransient<MainPage>();
        builder.Services.AddTransient<HomePage>();
        builder.Services.AddTransient<ChatPage>();
        builder.Services.AddTransient<SearchPlatePage>();
        builder.Services.AddTransient<NotificationsPage>();
        builder.Services.AddTransient<TowSummaryPage>();
        builder.Services.AddTransient<MapPage>();
        builder.Services.AddTransient<TowRecordDetailsPage>();
        builder.Services.AddTransient<ImpoundLocationPage>();
        builder.Services.AddTransient<PhotoEvidencePage>();
        builder.Services.AddTransient<ReadyForReleasePage>();
        builder.Services.AddTransient<PaymentPage>();
        builder.Services.AddTransient<ProcessingPaymentPage>();
        builder.Services.AddTransient<PaymentResultPage>();
        builder.Services.AddTransient<VehicleStatusTrackingPage>();
        builder.Services.AddTransient<TrackedVehiclesPage>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
