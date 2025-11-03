using System.Globalization;
using PlanManager.Resources.Localization;

namespace PlanManager.Services
{
    public class LocalizationService
    {
        private const string LanguageKey = "app_language";

        public LocalizationService()
        {
            LoadLanguage(); // Вызов при создании
        }

        public void SetLanguage(string languageCode)
        {
            Preferences.Set(LanguageKey, languageCode);
            ApplyLanguage(languageCode);
        }

        public string GetCurrentLanguage()
        {
            return Preferences.Get(LanguageKey, "et");
        }


        public void LoadLanguage()
        {
            var lang = GetCurrentLanguage();
            ApplyLanguage(lang);
        }

        private void ApplyLanguage(string languageCode)
        {
            var culture = new CultureInfo(languageCode);
            CultureInfo.CurrentCulture = culture;
            CultureInfo.CurrentUICulture = culture;
            AppResources.Culture = culture;
        }

        public void RefreshUI()
        {
            MessagingCenter.Send(this, "LanguageChanged");
        }
    }
}