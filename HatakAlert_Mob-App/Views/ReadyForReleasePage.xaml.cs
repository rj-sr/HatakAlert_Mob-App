using HatakAlert_Mob_App.ViewModels;
namespace HatakAlert_Mob_App.Views;
public partial class ReadyForReleasePage : ContentPage
{
    public ReadyForReleasePage(ReadyForReleaseViewModel viewModel) { InitializeComponent(); BindingContext = viewModel; }
}
