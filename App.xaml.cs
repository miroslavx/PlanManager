using PlanManager.Services;

namespace PlanManager;

public partial class App : Application
{
    public App(ThemeService themeService, LocalizationService localizationService)
    {
        InitializeComponent();
        themeService.LoadTheme();
        localizationService.LoadLanguage();

        MainPage = new AppShell();
    }
}