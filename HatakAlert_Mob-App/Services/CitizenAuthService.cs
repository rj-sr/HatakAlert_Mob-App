using HatakAlert_Mob_App.Models;

namespace HatakAlert_Mob_App.Services;

public interface ICitizenAuthService
{
    Task<CitizenAuthResponse> LoginAsync(string email, string password, CancellationToken cancellationToken = default);
    Task<CitizenAuthResponse> RegisterAsync(string email, string password, string plateNumber, string qrValue, CancellationToken cancellationToken = default);
}

public sealed class CitizenAuthService(HatakApiClient api) : ICitizenAuthService
{
    public async Task<CitizenAuthResponse> LoginAsync(string email, string password, CancellationToken cancellationToken = default)
    {
        var response = await api.PostAsync<CitizenAuthResponse>("api/citizen-auth/login", new { email, password }, cancellationToken);
        api.SetSessionToken(response.SessionToken);
        return response;
    }

    public async Task<CitizenAuthResponse> RegisterAsync(string email, string password, string plateNumber, string qrValue, CancellationToken cancellationToken = default)
    {
        var response = await api.PostAsync<CitizenAuthResponse>("api/citizen-auth/register", new
        {
            email, password, plateNumber, nationalIdQrValue = qrValue, consentGranted = true
        }, cancellationToken);
        api.SetSessionToken(response.SessionToken);
        return response;
    }
}
