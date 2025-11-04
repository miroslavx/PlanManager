using PlanManager.ViewModels;
using PlanManager.Services;

namespace PlanManager.Views;

public partial class SettingsPage : ContentPage
{
    private readonly ThemeService _themeService;

    public SettingsPage(SettingsViewModel viewModel, ThemeService themeService)
    {
        InitializeComponent();
        BindingContext = viewModel;
        _themeService = themeService;
        backButton.Command = new Command(async () => await GoBack());

        MessagingCenter.Subscribe<SettingsViewModel>(this, "ThemeChanged", (sender) =>
        {
            ApplyTheme();
        });

        ApplyTheme();
    }

    private async Task GoBack()
    {
        MessagingCenter.Send(this, "ThemeChanged");
        await Shell.Current.GoToAsync("..");
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        ApplyTheme();
    }

    private void ApplyTheme()
    {
        var colors = _themeService.GetCurrentThemeColors();

        page.BackgroundColor = colors.Background;
        scrollView.BackgroundColor = colors.Background;

        headerGrid.BackgroundColor = colors.Primary;
        headerLabel.TextColor = colors.Surface;
        backButton.TextColor = colors.Surface;

        languageFrame.BackgroundColor = colors.CardBackground;
        languageFrame.BorderColor = colors.Border;
        themeFrame.BackgroundColor = colors.CardBackground;
        themeFrame.BorderColor = colors.Border;
        sortFrame.BackgroundColor = colors.CardBackground;
        sortFrame.BorderColor = colors.Border;
        soundFrame.BackgroundColor = colors.CardBackground;
        soundFrame.BorderColor = colors.Border;

        languageLabel.TextColor = colors.Primary;
        themeLabel.TextColor = colors.Text;
        sortLabel.TextColor = colors.Primary;
        soundLabel.TextColor = colors.Text;

        languagePicker.TextColor = colors.Text;
        languagePicker.BackgroundColor = colors.CardBackground;
        themePicker.TextColor = colors.Text;
        themePicker.BackgroundColor = colors.CardBackground;
        sortPicker.TextColor = colors.Text;
        sortPicker.BackgroundColor = colors.CardBackground;

        soundSwitch.OnColor = colors.Primary;

        decor1.Color = colors.Primary;
        decor2.Color = colors.Secondary;
        decor3.Color = colors.Accent;

        footerLabel.TextColor = colors.TextSecondary;
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        MessagingCenter.Unsubscribe<SettingsViewModel>(this, "ThemeChanged");
    }
}