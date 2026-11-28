namespace BookShelf.App.Views;
public partial class CreditsPage : ContentPage
{
    public CreditsPage()
    {
        InitializeComponent();
        var theme = Preferences.Default.Get("appearance", 0); ThemePicker.SelectedIndex = theme;
    }
    private void Theme_Changed(object? sender, EventArgs e)
    {
        if (ThemePicker.SelectedIndex < 0 || Application.Current == null) return;
        Preferences.Default.Set("appearance", ThemePicker.SelectedIndex);
        Application.Current.UserAppTheme = ThemePicker.SelectedIndex switch { 1 => AppTheme.Light, 2 => AppTheme.Dark, _ => AppTheme.Unspecified };
    }
}
