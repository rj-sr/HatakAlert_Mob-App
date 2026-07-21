using System.ComponentModel;
using System.Windows.Input;
using HatakAlert_Mob_App.Models;
using HatakAlert_Mob_App.Services;

namespace HatakAlert_Mob_App.ViewModels;

public sealed class PaymentResultViewModel : INotifyPropertyChanged
{
    private readonly INavigationService _navigation;
    private PaymentResult? _result;

    public PaymentResultViewModel(INavigationService navigation)
    {
        _navigation = navigation;
        TrackStatusCommand = new Command(async () => await TrackStatusAsync());
        TryAgainCommand = new Command(async () => await _navigation.ReturnToPaymentAsync());
        BackHomeCommand = new Command(async () => await _navigation.ReturnToHomeAsync());
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    public bool IsSuccess => _result?.Status == PaymentResultStatus.Success;
    public bool IsFailed => _result?.Status == PaymentResultStatus.Failed;
    public string Amount => _result is null ? string.Empty : $"₱ {_result.Amount:N0}";
    public string ReferenceNumber => _result?.ReferenceNumber ?? string.Empty;
    public string PlateNumber => _result?.PlateNumber ?? string.Empty;
    public string ProcessedOn => _result?.ProcessedOn ?? string.Empty;
    public ICommand TrackStatusCommand { get; }
    public ICommand TryAgainCommand { get; }
    public ICommand BackHomeCommand { get; }

    public void Initialize(PaymentResult result)
    {
        _result = result;
        foreach (var name in new[] { nameof(IsSuccess), nameof(IsFailed), nameof(Amount), nameof(ReferenceNumber), nameof(PlateNumber), nameof(ProcessedOn) })
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }

    private Task TrackStatusAsync() => _result is null
        ? Task.CompletedTask
        : _navigation.GoToVehicleStatusAsync(_result.TowRecordId);
}
