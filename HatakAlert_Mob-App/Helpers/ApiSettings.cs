namespace HatakAlert_Mob_App.Helpers;

public static class ApiSettings
{
    // Paste the deployed Hatak API address here (for example,
    // "https://hatak-api.example.com/"). Leave empty to use the local
    // Windows/Android emulator defaults below.
    public const string HATAK_API_ENDPOINT = "";

    private const string BaseUrlPreference = "HatakAlert.ApiBaseUrl";
    private const string ClientIdPreference = "HatakAlert.ClientId";

    public static string BaseUrl
    {
        get
        {
            if (!string.IsNullOrWhiteSpace(HATAK_API_ENDPOINT))
                return NormalizeBaseUrl(HATAK_API_ENDPOINT);

            var environmentValue = Environment.GetEnvironmentVariable("HATAK_API_BASE_URL");
            if (!string.IsNullOrWhiteSpace(environmentValue))
                return NormalizeBaseUrl(environmentValue);

            var savedValue = Preferences.Default.Get(BaseUrlPreference, string.Empty);
            if (!string.IsNullOrWhiteSpace(savedValue))
                return NormalizeBaseUrl(savedValue);

#if ANDROID
            return "http://10.0.2.2:5177/";
#else
            return "http://localhost:5177/";
#endif
        }
    }

    public static string ClientId
    {
        get
        {
            var value = Preferences.Default.Get(ClientIdPreference, string.Empty);
            if (!string.IsNullOrWhiteSpace(value)) return value;

            value = Guid.NewGuid().ToString("N");
            Preferences.Default.Set(ClientIdPreference, value);
            return value;
        }
    }

    public static string DisplayName =>
        Environment.GetEnvironmentVariable("HATAK_DISPLAY_NAME") ?? "Juan Dela Cruz";

    public static string PlateNumbers =>
        Environment.GetEnvironmentVariable("HATAK_PLATE_NUMBERS") ?? string.Empty;

    public static void SetBaseUrl(string baseUrl) =>
        Preferences.Default.Set(BaseUrlPreference, NormalizeBaseUrl(baseUrl));

    private static string NormalizeBaseUrl(string value) => value.Trim().TrimEnd('/') + "/";
}
