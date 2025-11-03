using PlanManager.ViewModels;
using PlanManager.Services;

namespace PlanManager.Views;

public partial class MainPage : ContentPage
{
    private readonly ThemeService _themeService;

    public MainPage(MainViewModel viewModel, ThemeService themeService)
    {
        InitializeComponent();
        BindingContext = viewModel;
        _themeService = themeService;

        // Подписываемся на изменение темы
        MessagingCenter.Subscribe<SettingsViewModel>(this, "ThemeChanged", (sender) =>
        {
            ApplyTheme();
        });

        // Применяем тему при загрузке
        ApplyTheme();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        if (BindingContext is MainViewModel vm)
        {
            vm.LoadTasksCommand.Execute(null);
        }

        ApplyTheme();
    }

    private void ApplyTheme()
    {
        var colors = _themeService.GetCurrentThemeColors();

        // Фон страницы
        page.BackgroundColor = colors.Background;

        // Шапка
        headerGrid.BackgroundColor = colors.Primary;
        headerLabel.TextColor = colors.Surface;
        settingsButton.TextColor = colors.Surface;

        // CollectionView фон
        tasksCollectionView.BackgroundColor = colors.Background;

        // Empty view
        emptyLabel.TextColor = colors.TextSecondary;
        emptyArrow.TextColor = colors.Primary;

        // Кнопка добавления
        addButtonGrid.BackgroundColor = colors.Secondary;
        addButton.TextColor = colors.Surface;
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        MessagingCenter.Unsubscribe<SettingsViewModel>(this, "ThemeChanged");
    }
}