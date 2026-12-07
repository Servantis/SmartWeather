namespace SmartWeather;

public partial class AppShell : Shell
{
    public AppShell(
        MainPage mainPage)
    {
        InitializeComponent();

        MainShellContent.Content =
            mainPage;
    }
}