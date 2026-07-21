using Microsoft.Extensions.DependencyInjection;
using HatakAlert_Mob_App.Views;

namespace HatakAlert_Mob_App.Services;

public sealed class NavigationService(IServiceProvider services) : INavigationService
{
    public async Task GoToHomeAsync()
    {
        var navigation = Application.Current?.Windows.FirstOrDefault()?.Page?.Navigation;
        if (navigation is null)
            return;

        await navigation.PushAsync(services.GetRequiredService<HomePage>());
    }
}
