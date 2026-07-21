using HatakAlert_Mob_App.ViewModels;
namespace HatakAlert_Mob_App.Views;
public partial class PaymentPage : ContentPage
{
    public PaymentPage(PaymentViewModel viewModel) { InitializeComponent(); BindingContext = viewModel; }
}
