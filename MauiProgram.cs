using Microsoft.Extensions.Logging;
using PlanManager.Services;
using PlanManager.ViewModels;
using PlanManager.Views;
using Plugin.Maui.Audio;

namespace PlanManager;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                fonts.AddFont("ST-Kooperativ.ttf", "STKooperativ"); // ДОБАВЛЕНО
            });

        // Регистрация Audio Plugin
        builder.Services.AddSingleton(AudioManager.Current);

        // Регистрация сервисов
        builder.Services.AddSingleton<DatabaseService>();
        builder.Services.AddSingleton<ThemeService>();
        builder.Services.AddSingleton<LocalizationService>();
        builder.Services.AddSingleton<AudioService>();

        // Регистрация ViewModels
        builder.Services.AddTransient<MainViewModel>();
        builder.Services.AddTransient<TaskDetailViewModel>();
        builder.Services.AddTransient<SettingsViewModel>();

        // Регистрация Views - ОБНОВИ ЭТУ СЕКЦИЮ
        builder.Services.AddTransient<MainPage>(sp => new MainPage(
            sp.GetRequiredService<MainViewModel>(),
            sp.GetRequiredService<ThemeService>()
        ));

        builder.Services.AddTransient<TaskDetailPage>(sp => new TaskDetailPage(
            sp.GetRequiredService<TaskDetailViewModel>(),
            sp.GetRequiredService<ThemeService>()
        ));

        builder.Services.AddTransient<SettingsPage>(sp => new SettingsPage(
            sp.GetRequiredService<SettingsViewModel>(),
            sp.GetRequiredService<ThemeService>()
        ));

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}