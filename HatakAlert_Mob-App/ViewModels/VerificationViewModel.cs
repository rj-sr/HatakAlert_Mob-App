using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using HatakAlert_Mob_App.Services;

namespace HatakAlert_Mob_App.ViewModels;

public sealed class VerificationViewModel : INotifyPropertyChanged
{
    private readonly IVerificationService _verificationService;
    private readonly INavigationService _navigationService;
    private VerificationState _state = VerificationState.Ready;
    private bool _isBusy;

    public VerificationViewModel(
        IVerificationService verificationService,
        INavigationService navigationService)
    {
        _verificationService = verificationService;
        _navigationService = navigationService;
        ActionCommand = new Command(async () => await ExecuteActionAsync(), () => !IsBusy);
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    public ICommand ActionCommand { get; }

    public VerificationIcon Icon => _state switch
    {
        VerificationState.Success => VerificationIcon.Success,
        VerificationState.Pending => VerificationIcon.Pending,
        VerificationState.Failed => VerificationIcon.Failed,
        _ => VerificationIcon.Identity
    };

    public string StatusText => _state switch
    {
        VerificationState.Success => "Verification Successful",
        VerificationState.Pending => "Pending Verification",
        VerificationState.Failed => "Verification Failed",
        _ => string.Empty
    };

    public Color StatusColor => _state switch
    {
        VerificationState.Success => Color.FromArgb("#16B53A"),
        VerificationState.Pending => Color.FromArgb("#F4B900"),
        VerificationState.Failed => Color.FromArgb("#FF1717"),
        _ => Colors.Transparent
    };

    public bool HasStatus => _state != VerificationState.Ready;

    public string ActionText => _state switch
    {
        VerificationState.Failed => "Try Again",
        VerificationState.Success or VerificationState.Pending => "Continue",
        _ => "Verify"
    };

    private bool IsBusy
    {
        get => _isBusy;
        set
        {
            if (_isBusy == value)
                return;

            _isBusy = value;
            ((Command)ActionCommand).ChangeCanExecute();
        }
    }

    private async Task ExecuteActionAsync()
    {
        if (_state == VerificationState.Success)
        {
            await _navigationService.GoToHomeAsync();
            return;
        }

        if (_state == VerificationState.Pending)
        {
            return;
        }

        try
        {
            IsBusy = true;
            State = await _verificationService.VerifyAsync();
        }
        finally
        {
            IsBusy = false;
        }
    }

    private VerificationState State
    {
        set
        {
            if (_state == value)
                return;

            _state = value;
            OnPropertyChanged(nameof(Icon));
            OnPropertyChanged(nameof(StatusText));
            OnPropertyChanged(nameof(StatusColor));
            OnPropertyChanged(nameof(HasStatus));
            OnPropertyChanged(nameof(ActionText));
        }
    }

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}
