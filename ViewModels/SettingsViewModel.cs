using System.Windows.Input;
using PlanManager.Services;

namespace PlanManager.ViewModels
{
    public class SettingsViewModel : BaseViewModel
    {
        private readonly ThemeService _theme;
        private readonly LocalizationService _localization;
        private readonly AudioService _audio;

        private string _selectedLanguage;
        private string _selectedTheme;
        private bool _soundEnabled;
        private string _selectedSortOrder;

        public List<string> Languages { get; } = new() { "et", "en", "ru" };

        public List<string> Themes { get; } = new()
        {
            "Constructivism",  
            "Bauhaus",        
            "DeStijl",          
            "SwissDesign",     
            "DarkMode"
        };

        public List<string> SortOrders { get; } = new() { "Date", "Priority", "Title" };

        public string SelectedLanguage
        {
            get => _selectedLanguage;
            set
            {
                SetProperty(ref _selectedLanguage, value);
                _localization.SetLanguage(value);
                _localization.RefreshUI();
            }
        }

        public string SelectedTheme
        {
            get => _selectedTheme;
            set
            {
                SetProperty(ref _selectedTheme, value);
                _theme.SetTheme(value);
               
                MessagingCenter.Send(this, "ThemeChanged");
            }
        }

        public bool SoundEnabled
        {
            get => _soundEnabled;
            set
            {
                SetProperty(ref _soundEnabled, value);
                Preferences.Set("sound_enabled", value);
            }
        }

        public string SelectedSortOrder
        {
            get => _selectedSortOrder;
            set
            {
                SetProperty(ref _selectedSortOrder, value);
                Preferences.Set("sort_order", value);
            }
        }

        public ICommand BackCommand { get; }

        public SettingsViewModel(ThemeService theme, LocalizationService localization, AudioService audio)
        {
            _theme = theme;
            _localization = localization;
            _audio = audio;

            _selectedLanguage = _localization.GetCurrentLanguage();
            _selectedTheme = _theme.GetCurrentTheme();
            _soundEnabled = Preferences.Get("sound_enabled", true);
            _selectedSortOrder = Preferences.Get("sort_order", "Date");

            BackCommand = new Command(async () => await Back());
        }

        private async Task Back()
        {
            await _audio.PlayClickSound();
            await Shell.Current.GoToAsync("..");
        }
    }
}