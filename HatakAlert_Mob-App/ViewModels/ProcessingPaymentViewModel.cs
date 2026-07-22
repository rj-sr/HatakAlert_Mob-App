using System.ComponentModel;
using System.Runtime.CompilerServices;
using HatakAlert_Mob_App.Models;
using HatakAlert_Mob_App.Services;

namespace HatakAlert_Mob_App.ViewModels;

public sealed class ProcessingPaymentViewModel(
    IPaymentService paymentService,
    INavigationService navigationService) : INotifyPropertyChanged
{
    private bool _isProcessing;
    private PaymentSession? _paymentSession;

    public event PropertyChangedEventHandler? PropertyChanged;

    public bool IsProcessing
    {
        get => _isProcessing;
        private set
        {
            if (_isProcessing == value) return;
            _isProcessing = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsProcessing)));
        }
    }

    public async Task InitializeAsync(string towRecordId, string paymentMethodId)
    {
        IsProcessing = true;
        _paymentSession = await paymentService.CreatePaymentSessionAsync(towRecordId, paymentMethodId);
        if (!string.IsNullOrWhiteSpace(_paymentSession.CheckoutUrl))
            await Launcher.Default.OpenAsync(_paymentSession.CheckoutUrl);
        var result = await paymentService.GetPaymentResultAsync(_paymentSession.SessionId);
        IsProcessing = false;
        await navigationService.GoToPaymentResultAsync(result);
    }
}
