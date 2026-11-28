namespace BookShelf.App;
public partial class App : Application
{
    public App(IServiceProvider services)
    {
        InitializeComponent();
        UserAppTheme = Preferences.Default.Get("appearance", 0) switch { 1 => AppTheme.Light, 2 => AppTheme.Dark, _ => AppTheme.Unspecified };
        MainPage = services.GetRequiredService<AppShell>();
    }
}
