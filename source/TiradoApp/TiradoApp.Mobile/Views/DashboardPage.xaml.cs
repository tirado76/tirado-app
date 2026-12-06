using TiradoApp.Mobile.Services;

namespace TiradoApp.Mobile.Views;

public partial class DashboardPage : ContentPage
{
    private readonly AuthService _authService;

    public DashboardPage(AuthService authService)
    {
        InitializeComponent();
        _authService = authService;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        WelcomeLabel.Text = await _authService.GetDashboardDataAsync();
    }

    private async void OnLogoutClicked(object sender, EventArgs e)
    {
        _authService.Logout();
        await Shell.Current.GoToAsync($"//{nameof(LoginPage)}");
    }
}
