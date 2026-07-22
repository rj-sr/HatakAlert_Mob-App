# HatakAlert MAUI app

The app is wired to the Hatak mobile API through the implementations in `HatakAlert_Mob-App/Services`. The completed XAML pages use the existing service interfaces; no page-specific API calls are required.

## API address

The development defaults are:

- Windows: `http://localhost:5177/`
- Android emulator: `http://10.0.2.2:5177/`

Override the address with the `HATAK_API_BASE_URL` environment variable during development, or call `ApiSettings.SetBaseUrl(...)` from application setup for a deployed URL. Always use HTTPS for a deployed build.

For the simplest deployment setup, paste the API URL once into `ApiSettings.HATAK_API_ENDPOINT`. Every mobile API service reuses that value through `HatakApiClient`.

Optional development values are:

- `HATAK_DISPLAY_NAME` — name displayed on the home screen.
- `HATAK_PLATE_NUMBERS` — comma-separated plates used to limit mobile results until citizen authentication is added.

## Local run

Start Hatak API with the HTTP launch profile before running the app:

```powershell
dotnet run --project HatakAlert_API/HatakAlert_API.csproj --launch-profile http
```

Hatak API requires `ConnectionStrings:DefaultConnection`. eGovPay checkout additionally requires the eGovPay configuration documented in the API README.
