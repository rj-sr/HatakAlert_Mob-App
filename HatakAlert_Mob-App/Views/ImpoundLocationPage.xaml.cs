using HatakAlert_Mob_App.ViewModels;
namespace HatakAlert_Mob_App.Views;
public partial class ImpoundLocationPage : ContentPage
{
    public ImpoundLocationPage(ImpoundLocationViewModel viewModel) { InitializeComponent(); BindingContext = viewModel; }
}
