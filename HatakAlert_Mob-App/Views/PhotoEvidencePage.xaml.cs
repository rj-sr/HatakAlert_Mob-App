using HatakAlert_Mob_App.ViewModels;
namespace HatakAlert_Mob_App.Views;
public partial class PhotoEvidencePage : ContentPage
{
    public PhotoEvidencePage(PhotoEvidenceViewModel viewModel) { InitializeComponent(); BindingContext = viewModel; }
}
