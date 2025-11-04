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

        MessagingCenter.Subscribe<SettingsViewModel>(this, "ThemeChanged", (sender) =>
        {
            ApplyTheme();
        });

        MessagingCenter.Subscribe<SettingsPage>(this, "ThemeChanged", (sender) =>
        {
            ApplyTheme();
        });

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

        page.BackgroundColor = colors.Background;
        headerGrid.BackgroundColor = colors.Primary;
        headerLabel.TextColor = colors.Surface;
        settingsButton.TextColor = colors.Surface;
        tasksCollectionView.BackgroundColor = colors.Background;
        emptyLabel.TextColor = colors.TextSecondary;
        emptyArrow.TextColor = colors.Primary;
        addButtonGrid.BackgroundColor = colors.Secondary;
        addButton.TextColor = colors.Surface;
        refreshView.RefreshColor = colors.Primary;

        if (BindingContext is MainViewModel vm)
        {
            foreach (var task in vm.Tasks)
            {

            }
        }
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        MessagingCenter.Unsubscribe<SettingsViewModel>(this, "ThemeChanged");
        MessagingCenter.Unsubscribe<SettingsPage>(this, "ThemeChanged");
    }
}