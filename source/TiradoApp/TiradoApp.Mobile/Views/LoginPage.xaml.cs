using TiradoApp.Mobile.Services;

namespace TiradoApp.Mobile.Views
{

	public partial class LoginPage : ContentPage
	{
        private readonly AuthService _authService;
        private string _pendingEmail = string.Empty;

        public LoginPage(AuthService authService)
        {
            InitializeComponent();
            _authService = authService;
        }

        private async void OnLoginClicked(object sender, EventArgs e)
        {
            LoadingSpinner.IsVisible = LoadingSpinner.IsRunning = true;
            _pendingEmail = EmailEntry.Text ?? string.Empty;

            var result = await _authService.LoginAsync(_pendingEmail, PasswordEntry.Text ?? string.Empty);

            LoadingSpinner.IsVisible = LoadingSpinner.IsRunning = false;

            if (!result.Success)
            {
                await DisplayAlertAsync("Login Failed", "Invalid Email or password.", "OK");
                return;
            }

            if (result.RequiresTwoFactor)
            {
                CredentialsSection.IsVisible = false;
                TwoFactorSection.IsVisible = true;
            }
            else
            {
                await Shell.Current.GoToAsync($"//{nameof(DashboardPage)}");
            }
        }

        private async void OnVerify2FaClicked(object sender, EventArgs e)
        {
            LoadingSpinner.IsVisible = LoadingSpinner.IsRunning = true;

            bool verified = await _authService.VerifyTwoFactorAsync(_pendingEmail, OtpEntry.Text ?? string.Empty);

            LoadingSpinner.IsVisible = LoadingSpinner.IsRunning = false;

            if (verified)
            {
                ResetUi();
                await Shell.Current.GoToAsync($"//{nameof(DashboardPage)}");
            }
            else
            {
                await DisplayAlertAsync("Verification Failed", "Invalid or expired 6-digit code.", "OK");
            }
        }

        private void OnBackToLoginClicked(object sender, EventArgs e) => ResetUi();

        private void ResetUi()
        {
            OtpEntry.Text = string.Empty;
            TwoFactorSection.IsVisible = false;
            CredentialsSection.IsVisible = true;
        }

        private async void OnGoToRegisterClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync($"//{nameof(RegisterPage)}");
        }

    }
}