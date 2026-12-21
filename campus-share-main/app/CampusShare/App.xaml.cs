namespace CampusShare;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();
        // Интерфейс рассчитан на светлую тему
        UserAppTheme = AppTheme.Light;
        MainPage = new AppShell();
    }
}
