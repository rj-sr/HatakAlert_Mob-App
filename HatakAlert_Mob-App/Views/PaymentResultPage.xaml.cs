using HatakAlert_Mob_App.ViewModels;
namespace HatakAlert_Mob_App.Views;
public partial class PaymentResultPage : ContentPage
{
    public PaymentResultPage(PaymentResultViewModel viewModel) { InitializeComponent(); BindingContext = viewModel; }
}
