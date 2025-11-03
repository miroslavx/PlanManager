using PlanManager.ViewModels;
using PlanManager.Services;

namespace PlanManager.Views;

public partial class TaskDetailPage : ContentPage
{
    private readonly ThemeService _themeService;

    public TaskDetailPage(TaskDetailViewModel viewModel, ThemeService themeService)
    {
        InitializeComponent();
        BindingContext = viewModel;
        _themeService = themeService;

        MessagingCenter.Subscribe<SettingsViewModel>(this, "ThemeChanged", (sender) =>
        {
            ApplyTheme();
        });

        ApplyTheme();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        ApplyTheme();
    }

    private void ApplyTheme()
    {
        var colors = _themeService.GetCurrentThemeColors();

        // Фон
        page.BackgroundColor = colors.Background;
        scrollView.BackgroundColor = colors.Background;

        // Шапка
        headerGrid.BackgroundColor = colors.Primary;
        backButton.TextColor = colors.Surface;
        headerLabel.TextColor = colors.Surface;

        // Фреймы
        titleFrame.BackgroundColor = colors.CardBackground;
        titleFrame.BorderColor = colors.Border;
        descFrame.BackgroundColor = colors.CardBackground;
        descFrame.BorderColor = colors.Border;
        dateFrame.BackgroundColor = colors.CardBackground;
        dateFrame.BorderColor = colors.Border;
        priorityFrame.BackgroundColor = colors.CardBackground;
        priorityFrame.BorderColor = colors.Border;

        // Лейблы
        titleLabel.TextColor = colors.Primary;
        descLabel.TextColor = colors.Text;
        dateLabel.TextColor = colors.Primary;
        priorityLabel.TextColor = colors.Text;
        completedLabel.TextColor = colors.Text;

        // Инпуты
        titleEntry.TextColor = colors.Text;
        descEditor.TextColor = colors.Text;
        datePicker.TextColor = colors.Text;
        priorityPicker.TextColor = colors.Text;

        // Чекбокс
        completedCheckbox.Color = colors.Primary;

        // Декор
        decor1.Color = colors.Primary;
        decor2.Color = colors.Secondary;
        decor3.Color = colors.Primary;

        // Кнопки
        saveButton.BackgroundColor = colors.Primary;
        saveButton.TextColor = colors.Surface;
        cancelButton.BackgroundColor = colors.CardBackground;
        cancelButton.TextColor = colors.Text;
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        MessagingCenter.Unsubscribe<SettingsViewModel>(this, "ThemeChanged");
    }
}