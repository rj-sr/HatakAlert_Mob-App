namespace HatakAlert_Mob_App.Views;

public partial class QrScannerPage : ContentPage
{
    private Action<string>? _onScanned;
    private int _handled;

    public QrScannerPage() => InitializeComponent();

    public void Initialize(Action<string> onScanned) { _onScanned = onScanned; _handled = 0; }

    private void OnBarcodesDetected(object? sender, ZXing.Net.Maui.BarcodeDetectionEventArgs e)
    {
        var value = e.Results.FirstOrDefault()?.Value;
        if (string.IsNullOrWhiteSpace(value) || Interlocked.Exchange(ref _handled, 1) != 0) return;
        MainThread.BeginInvokeOnMainThread(async () => { _onScanned?.Invoke(value); await Navigation.PopAsync(); });
    }

    private async void OnBackTapped(object? sender, TappedEventArgs e) => await Navigation.PopAsync();
}
