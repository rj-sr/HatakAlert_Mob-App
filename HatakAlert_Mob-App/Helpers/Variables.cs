namespace HatakAlert_Mob_App.Helpers;

public static class Variables
{
    // Android manifest attributes require a compile-time constant.
    public const string GOOGLE_MAPS_ANDROID_API_KEY = "AIzaSyCsgIdLzDz_XCS1fI7acuQ-bdRErbIQ6xw";
    public const string GOOGLE_MAPS_IOS_API_KEY = GOOGLE_MAPS_ANDROID_API_KEY;

    private static string _runtimeGoogleMapsApiKey = GOOGLE_MAPS_ANDROID_API_KEY;

    public static string GoogleMapsApiKey => _runtimeGoogleMapsApiKey;

    // Call this with the maps key returned by the configuration API before loading map pages.
    public static void SetGoogleMapsApiKey(string apiKey)
    {
        if (!string.IsNullOrWhiteSpace(apiKey))
            _runtimeGoogleMapsApiKey = apiKey.Trim();
    }
}
