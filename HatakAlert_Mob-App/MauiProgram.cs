using HatakAlert_Mob_App.Services;
using HatakAlert_Mob_App.ViewModels;
using HatakAlert_Mob_App.Views;
using Microsoft.Extensions.Logging;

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

        builder.Services.AddSingleton<IVerificationService, PlaceholderVerificationService>();
        builder.Services.AddSingleton<IHomeService, PlaceholderHomeService>();
        builder.Services.AddSingleton<INavigationService, NavigationService>();
        builder.Services.AddTransient<VerificationViewModel>();
        builder.Services.AddTransient<HomeViewModel>();
        builder.Services.AddTransient<MainPage>();
        builder.Services.AddTransient<HomePage>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
