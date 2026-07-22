using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using HatakAlert_Mob_App.Services;

namespace HatakAlert_Mob_App.ViewModels;

public sealed class AuthViewModel : INotifyPropertyChanged
{
    private readonly ICitizenAuthService _auth;
    private readonly INavigationService _navigation;
    private bool _isRegister;
    private bool _isBusy;
    private string _email = string.Empty;
    private string _password = string.Empty;
    private string _confirmPassword = string.Empty;
    private string _plateNumber = string.Empty;
    private string _qrValue = string.Empty;
    private string _errorMessage = string.Empty;

    public AuthViewModel(ICitizenAuthService auth, INavigationService navigation)
    {
        _auth = auth;
        _navigation = navigation;
        SubmitCommand = new Command(async () => await SubmitAsync(), () => !IsBusy);
        ToggleModeCommand = new Command(ToggleMode);
        ScanQrCommand = new Command(async () => await _navigation.GoToQrScannerAsync(value => QrValue = value));
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    public bool IsLogin => !_isRegister;
    public bool IsRegister => _isRegister;
    public string Heading => IsRegister ? "Create your account" : "Welcome back";
    public string Subheading => IsRegister ? "Verify your vehicle ownership securely" : "Sign in to continue to HatakAlert";
    public string SubmitText => IsRegister ? "Register & Verify" : "Login";
    public string ToggleText => IsRegister ? "Already have an account? Login" : "New to HatakAlert? Register";
    public string QrStatus => string.IsNullOrWhiteSpace(QrValue) ? "No National ID QR scanned" : "National ID QR ready";
    public bool HasError => !string.IsNullOrWhiteSpace(ErrorMessage);
    public string Email { get => _email; set => Set(ref _email, value); }
    public string Password { get => _password; set => Set(ref _password, value); }
    public string ConfirmPassword { get => _confirmPassword; set => Set(ref _confirmPassword, value); }
    public string PlateNumber { get => _plateNumber; set => Set(ref _plateNumber, value); }
    public string QrValue { get => _qrValue; set { Set(ref _qrValue, value); OnPropertyChanged(nameof(QrStatus)); } }
    public string ErrorMessage { get => _errorMessage; private set { Set(ref _errorMessage, value); OnPropertyChanged(nameof(HasError)); } }
    public bool IsBusy { get => _isBusy; private set { Set(ref _isBusy, value); ((Command)SubmitCommand).ChangeCanExecute(); } }
    public ICommand SubmitCommand { get; }
    public ICommand ToggleModeCommand { get; }
    public ICommand ScanQrCommand { get; }

    private void ToggleMode()
    {
        _isRegister = !_isRegister;
        ErrorMessage = string.Empty;
        foreach (var name in new[] { nameof(IsLogin), nameof(IsRegister), nameof(Heading), nameof(Subheading), nameof(SubmitText), nameof(ToggleText) }) OnPropertyChanged(name);
    }

    private async Task SubmitAsync()
    {
        ErrorMessage = string.Empty;
        if (string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(Password)) { ErrorMessage = "Email and password are required."; return; }
        if (IsRegister && Password != ConfirmPassword) { ErrorMessage = "Passwords do not match."; return; }
        if (IsRegister && (string.IsNullOrWhiteSpace(PlateNumber) || string.IsNullOrWhiteSpace(QrValue))) { ErrorMessage = "Plate number and a scanned National ID QR are required."; return; }
        try
        {
            IsBusy = true;
            if (IsRegister) await _auth.RegisterAsync(Email, Password, PlateNumber, QrValue);
            else await _auth.LoginAsync(Email, Password);
            await _navigation.GoToVerificationAsync();
        }
        catch (Exception ex) when (ex is HatakApiException or HttpRequestException)
        {
            ErrorMessage = ex.Message;
        }
        finally { IsBusy = false; }
    }

    private void Set<T>(ref T field, T value, [CallerMemberName] string? name = null) { if (EqualityComparer<T>.Default.Equals(field, value)) return; field = value; OnPropertyChanged(name); }
    private void OnPropertyChanged([CallerMemberName] string? name = null) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
