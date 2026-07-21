using HatakAlert_Mob_App.ViewModels;
namespace HatakAlert_Mob_App.Views;
public partial class ProcessingPaymentPage : ContentPage
{
    public ProcessingPaymentPage(ProcessingPaymentViewModel viewModel) { InitializeComponent(); BindingContext = viewModel; }
}
