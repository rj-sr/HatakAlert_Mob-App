using HatakAlert_Mob_App.Views;

namespace HatakAlert_Mob_App;

public partial class App : Application
{
    private readonly AuthPage _authPage;

    public App(AuthPage authPage)
    {
        InitializeComponent();
        _authPage = authPage;
    }

    protected override Window CreateWindow(IActivationState? activationState) =>
        new(new NavigationPage(_authPage)
        {
            BarBackgroundColor = Color.FromArgb("#737373"),
            BarTextColor = Color.FromArgb("#E6E6E6")
        });
}
