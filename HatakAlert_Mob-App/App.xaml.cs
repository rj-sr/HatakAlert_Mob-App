using HatakAlert_Mob_App.Views;

namespace HatakAlert_Mob_App;

public partial class App : Application
{
    private readonly MainPage _mainPage;

    public App(MainPage mainPage)
    {
        InitializeComponent();
        _mainPage = mainPage;
    }

    protected override Window CreateWindow(IActivationState? activationState) =>
        new(new NavigationPage(_mainPage)
        {
            BarBackgroundColor = Color.FromArgb("#737373"),
            BarTextColor = Color.FromArgb("#E6E6E6")
        });
}
