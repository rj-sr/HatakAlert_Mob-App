using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Net.Http.Headers;
using HatakAlert_Mob_App.Helpers;

namespace HatakAlert_Mob_App.Services;

public sealed class HatakApiClient
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        PropertyNameCaseInsensitive = true
    };

    private readonly HttpClient _httpClient;
    private string? _sessionToken;

    public HatakApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
        _httpClient.BaseAddress = new Uri(ApiSettings.BaseUrl);
        _httpClient.Timeout = TimeSpan.FromSeconds(30);
        _httpClient.DefaultRequestHeaders.TryAddWithoutValidation("X-Client-Id", ApiSettings.ClientId);
        _httpClient.DefaultRequestHeaders.TryAddWithoutValidation("X-Display-Name", ApiSettings.DisplayName);
        if (!string.IsNullOrWhiteSpace(ApiSettings.PlateNumbers))
            _httpClient.DefaultRequestHeaders.TryAddWithoutValidation("X-Plate-Numbers", ApiSettings.PlateNumbers);
    }

    public void SetSessionToken(string token) => _sessionToken = token;

    public async Task<T> GetAsync<T>(string path, CancellationToken cancellationToken = default)
    {
        ApplySessionToken();
        using var response = await _httpClient.GetAsync(path, cancellationToken);
        return await ReadAsync<T>(response, cancellationToken);
    }

    public async Task<JsonElement> GetJsonAsync(string path, CancellationToken cancellationToken = default)
    {
        ApplySessionToken();
        using var response = await _httpClient.GetAsync(path, cancellationToken);
        await EnsureSuccessAsync(response, cancellationToken);
        using var document = await JsonDocument.ParseAsync(
            await response.Content.ReadAsStreamAsync(cancellationToken),
            cancellationToken: cancellationToken);
        return document.RootElement.Clone();
    }

    public async Task<T> PostAsync<T>(
        string path,
        object payload,
        CancellationToken cancellationToken = default)
    {
        ApplySessionToken();
        using var response = await _httpClient.PostAsJsonAsync(path, payload, JsonOptions, cancellationToken);
        return await ReadAsync<T>(response, cancellationToken);
    }

    public async Task PutAsync(string path, CancellationToken cancellationToken = default)
    {
        ApplySessionToken();
        using var response = await _httpClient.PutAsync(path, content: null, cancellationToken);
        await EnsureSuccessAsync(response, cancellationToken);
    }

    private void ApplySessionToken() => _httpClient.DefaultRequestHeaders.Authorization =
        string.IsNullOrWhiteSpace(_sessionToken) ? null : new AuthenticationHeaderValue("Bearer", _sessionToken);

    private static async Task<T> ReadAsync<T>(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        await EnsureSuccessAsync(response, cancellationToken);
        var value = await response.Content.ReadFromJsonAsync<T>(JsonOptions, cancellationToken);
        return value ?? throw new HatakApiException(response.StatusCode, "The HatakAlert API returned an empty response.");
    }

    private static async Task EnsureSuccessAsync(
        HttpResponseMessage response,
        CancellationToken cancellationToken)
    {
        if (response.IsSuccessStatusCode) return;

        var message = $"HatakAlert API request failed ({(int)response.StatusCode}).";
        try
        {
            using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync(cancellationToken));
            if (document.RootElement.TryGetProperty("message", out var value) &&
                !string.IsNullOrWhiteSpace(value.GetString()))
                message = value.GetString()!;
        }
        catch (JsonException)
        {
            // Preserve the status-based message for non-JSON responses.
        }

        throw new HatakApiException(response.StatusCode, message);
    }
}

public sealed class HatakApiException(HttpStatusCode statusCode, string message) : Exception(message)
{
    public HttpStatusCode StatusCode { get; } = statusCode;
}
