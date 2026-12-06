using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace TiradoApp.Mobile.Services;

public class AuthService
{
    private readonly HttpClient _httpClient;
    private const string TokenKey = "jwt_auth_token";

    // Adjust port to match your Web API launchSettings.json
    private static readonly string BaseUrl = DeviceInfo.Platform == DevicePlatform.Android
        ? "http://10.0.2"
        : "http://localhost:5000/api/auth";

    public AuthService()
    {
        _httpClient = new HttpClient { BaseAddress = new Uri(BaseUrl + "/") };
    }

    public record RegisterResult(bool Success, string Message);

    public async Task<RegisterResult> RegisterAsync(string email, string password)
    {
        var response = await _httpClient.PostAsJsonAsync("register", new { Email = email, Password = password });

        if (response.IsSuccessStatusCode)
            return new RegisterResult(true, "Account created! You can now log in.");

        var error = await response.Content.ReadAsStringAsync();
        return new RegisterResult(false, string.IsNullOrWhiteSpace(error) ? "Registration failed." : error);
    }

    public record LoginResult(bool Success, bool RequiresTwoFactor);

    public async Task<LoginResult> LoginAsync(string email, string password)
    {
        var response = await _httpClient.PostAsJsonAsync("login", new { Email = email, Password = password });
        if (!response.IsSuccessStatusCode) return new LoginResult(false, false);

        var result = await response.Content.ReadFromJsonAsync<AuthApiResponse>();
        if (result is null) return new LoginResult(false, false);

        if (result.RequiresTwoFactor)
            return new LoginResult(true, true);

        if (!string.IsNullOrWhiteSpace(result.Token))
        {
            await SecureStorage.Default.SetAsync(TokenKey, result.Token);
            return new LoginResult(true, false);
        }

        return new LoginResult(false, false);
    }

    public async Task<bool> VerifyTwoFactorAsync(string email, string code)
    {
        var response = await _httpClient.PostAsJsonAsync("verify-2fa", new { Email = email, Code = code });
        if (!response.IsSuccessStatusCode) return false;

        var result = await response.Content.ReadFromJsonAsync<AuthApiResponse>();
        if (string.IsNullOrWhiteSpace(result?.Token)) return false;

        await SecureStorage.Default.SetAsync(TokenKey, result.Token);
        return true;
    }


    private record AuthApiResponse(bool RequiresTwoFactor, string Token);

    public async Task<string> GetDashboardDataAsync()
    {
        var token = await SecureStorage.Default.GetAsync(TokenKey);
        if (string.IsNullOrEmpty(token)) return "Unauthorized";

        _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        var response = await _httpClient.GetAsync("dashboard-data");

        if (!response.IsSuccessStatusCode) return "Session expired.";

        var data = await response.Content.ReadFromJsonAsync<DashboardResponse>();
        return data?.Message ?? "No data";
    }

    public void Logout() => SecureStorage.Default.Remove(TokenKey);

    private record TokenResponse(string Token);
    private record DashboardResponse(string Message);
}
