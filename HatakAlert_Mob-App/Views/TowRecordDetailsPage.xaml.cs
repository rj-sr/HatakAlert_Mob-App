using HatakAlert_Mob_App.ViewModels;
namespace HatakAlert_Mob_App.Views;
public partial class TowRecordDetailsPage : ContentPage
{
    public TowRecordDetailsPage(TowRecordDetailsViewModel viewModel) { InitializeComponent(); BindingContext = viewModel; }
}
