namespace PlanManager.Models
{
    public class AppSettings
    {
        public string Language { get; set; } = "et"; // et, en, ru
        public string Theme { get; set; } = "Light"; // Light, Dark
        public bool SoundEnabled { get; set; } = true;
        public string SortOrder { get; set; } = "Date"; // Date, Priority, Title
    }
}