using TiradoApp.Mobile.Services;
using TiradoApp.Mobile.Views;

namespace TiradoApp.Mobile.Views;

public partial class RegisterPage : ContentPage
{
    private readonly AuthService _authService;

    public RegisterPage(AuthService authService)
    {
        InitializeComponent();
        _authService = authService;
    }

    private async void OnRegisterClicked(object sender, EventArgs e)
    {
        var email = EmailEntry.Text?.Trim() ?? string.Empty;
        var password = PasswordEntry.Text ?? string.Empty;
        var confirm = ConfirmPasswordEntry.Text ?? string.Empty;

        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            await DisplayAlertAsync("Validation Error", "Email and password are required.", "OK");
            return;
        }

        if (password != confirm)
        {
            await DisplayAlertAsync("Validation Error", "Passwords do not match.", "OK");
            return;
        }

        LoadingSpinner.IsVisible = LoadingSpinner.IsRunning = true;
        var result = await _authService.RegisterAsync(email, password);
        LoadingSpinner.IsVisible = LoadingSpinner.IsRunning = false;

        if (result.Success)
        {
            await DisplayAlertAsync("Success", result.Message, "OK");
            await Shell.Current.GoToAsync($"//{nameof(LoginPage)}");
        }
        else
        {
            await DisplayAlertAsync("Registration Failed", result.Message, "OK");
        }
    }

    private async void OnBackToLoginClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync($"//{nameof(LoginPage)}");
    }
}
