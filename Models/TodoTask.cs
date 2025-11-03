using SQLite;

namespace PlanManager.Models
{
    [SQLite.Table("tasks")]
    public class TodoTask
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [SQLite.MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public DateTime DueDate { get; set; } = DateTime.Now;

        public bool IsCompleted { get; set; }

        public string Priority { get; set; } = "Normal";

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [Ignore]
        public string PriorityColor => Priority switch
        {
            "High" => "#FF0000",
            "Normal" => "#000000",
            "Low" => "#808080",
            _ => "#000000"
        };

        [Ignore]
        public string DueDateFormatted => DueDate.ToString("dd.MM.yyyy HH:mm");

        [Ignore]
        public string StatusIcon => IsCompleted ? "✓" : "○";
    }
}