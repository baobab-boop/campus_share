using CampusShare.Services;

namespace CampusShare.Pages;

public partial class LoginPage : ContentPage
{
    private readonly IAuthService _auth;

    public LoginPage(IAuthService auth)
    {
        InitializeComponent();
        _auth = auth;
    }

    private void OnDemoClicked(object? sender, EventArgs e)
    {
        EmailEntry.Text = FakeAuthService.DemoEmail;
        PasswordEntry.Text = FakeAuthService.DemoPassword;
    }

    private void OnFieldChanged(object? sender, TextChangedEventArgs e)
    {
        // Ошибка поля пропадает, как только пользователь начинает его исправлять
        if (sender == EmailEntry) EmailError.IsVisible = false;
        if (sender == PasswordEntry) PasswordError.IsVisible = false;
    }

    private async void OnLoginClicked(object? sender, EventArgs e)
    {
        SetBusy(true);
        var result = await _auth.LoginAsync(EmailEntry.Text ?? string.Empty, PasswordEntry.Text ?? string.Empty);
        SetBusy(false);

        ShowError(EmailError, result.EmailError);
        ShowError(PasswordError, result.PasswordError);
        if (!result.Success) return;

        PasswordEntry.Text = string.Empty;
        await Shell.Current.GoToAsync("//main/feed");
    }

    private static void ShowError(Label label, string? text)
    {
        label.Text = text;
        label.IsVisible = !string.IsNullOrEmpty(text);
    }

    private void SetBusy(bool busy)
    {
        LoginButton.IsEnabled = !busy;
        Busy.IsRunning = Busy.IsVisible = busy;
    }
}
