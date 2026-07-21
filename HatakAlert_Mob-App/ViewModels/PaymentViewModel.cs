using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using HatakAlert_Mob_App.Models;
using HatakAlert_Mob_App.Services;

namespace HatakAlert_Mob_App.ViewModels;

public sealed class PaymentViewModel : INotifyPropertyChanged
{
    private readonly IPaymentService _paymentService;
    private readonly INavigationService _navigation;
    private PaymentDetails? _details;
    private PaymentMethod? _selectedPaymentMethod;
    private bool _isLoading;

    public PaymentViewModel(IPaymentService paymentService, INavigationService navigation)
    {
        _paymentService = paymentService;
        _navigation = navigation;
        BackCommand = new Command(async () => await _navigation.GoBackAsync());
        ProceedCommand = new Command(async () => await ProceedAsync(), () => CanProceed);
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    public ObservableCollection<PaymentFee> Fees { get; } = [];
    public ObservableCollection<PaymentMethod> PaymentMethods { get; } = [];
    public string PlateNumber => _details?.PlateNumber ?? string.Empty;
    public string TotalAmount => _details is null ? string.Empty : $"₱ {_details.TotalAmount:N0}";
    public string CompactTotal => _details is null ? string.Empty : $"₱{_details.TotalAmount:N0}";

    public PaymentMethod? SelectedPaymentMethod
    {
        get => _selectedPaymentMethod;
        set
        {
            if (_selectedPaymentMethod == value) return;
            _selectedPaymentMethod = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(CanProceed));
            ((Command)ProceedCommand).ChangeCanExecute();
        }
    }

    public bool IsLoading
    {
        get => _isLoading;
        private set
        {
            if (_isLoading == value) return;
            _isLoading = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(IsNotLoading));
            OnPropertyChanged(nameof(CanProceed));
            ((Command)ProceedCommand).ChangeCanExecute();
        }
    }

    public bool IsNotLoading => !IsLoading;
    public bool CanProceed => !IsLoading && SelectedPaymentMethod is not null;
    public ICommand BackCommand { get; }
    public ICommand ProceedCommand { get; }

    public async Task InitializeAsync(string towRecordId)
    {
        _details = await _paymentService.GetPaymentDetailsAsync(towRecordId);
        Fees.Clear();
        PaymentMethods.Clear();
        foreach (var fee in _details.Fees) Fees.Add(fee);
        foreach (var method in _details.PaymentMethods) PaymentMethods.Add(method);
        SelectedPaymentMethod = PaymentMethods.FirstOrDefault();
        OnPropertyChanged(nameof(PlateNumber));
        OnPropertyChanged(nameof(TotalAmount));
        OnPropertyChanged(nameof(CompactTotal));
    }

    private async Task ProceedAsync()
    {
        if (_details is null || SelectedPaymentMethod is null) return;
        await _navigation.GoToProcessingPaymentAsync(_details.TowRecordId, SelectedPaymentMethod.Id);
    }

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}
