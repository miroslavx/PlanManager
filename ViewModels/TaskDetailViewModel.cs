using System.Windows.Input;
using PlanManager.Models;
using PlanManager.Services;

namespace PlanManager.ViewModels
{
    [QueryProperty(nameof(TaskId), nameof(TaskId))]
    public class TaskDetailViewModel : BaseViewModel
    {
        private readonly DatabaseService _database;
        private readonly AudioService _audio;

        private int _taskId;
        private string _title = string.Empty;
        private string _description = string.Empty;
        private DateTime _dueDate = DateTime.Now;
        private string _priority = "Normal";
        private bool _isCompleted;

        public int TaskId
        {
            get => _taskId;
            set
            {
                _taskId = value;
                LoadTask();
            }
        }

        public string TaskTitle
        {
            get => _title;
            set => SetProperty(ref _title, value);
        }

        public string Description
        {
            get => _description;
            set => SetProperty(ref _description, value);
        }

        public DateTime DueDate
        {
            get => _dueDate;
            set => SetProperty(ref _dueDate, value);
        }

        public string Priority
        {
            get => _priority;
            set => SetProperty(ref _priority, value);
        }

        public bool IsCompleted
        {
            get => _isCompleted;
            set => SetProperty(ref _isCompleted, value);
        }

        public List<string> Priorities { get; } = new() { "Low", "Normal", "High" };

        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }

        public TaskDetailViewModel(DatabaseService database, AudioService audio)
        {
            _database = database;
            _audio = audio;

            SaveCommand = new Command(async () => await SaveTask());
            CancelCommand = new Command(async () => await Cancel());
        }

        private async void LoadTask()
        {
            if (TaskId == 0)
                return;

            var task = await _database.GetTaskByIdAsync(TaskId);
            if (task != null)
            {
                TaskTitle = task.Title;
                Description = task.Description;
                DueDate = task.DueDate;
                Priority = task.Priority;
                IsCompleted = task.IsCompleted;
            }
        }

        private async Task SaveTask()
        {
            await _audio.PlayClickSound();

            if (string.IsNullOrWhiteSpace(TaskTitle))
            {
                await Application.Current!.MainPage!.DisplayAlert("Ошибка", "Введите название задачи", "OK");
                return;
            }

            var task = new TodoTask
            {
                Id = TaskId,
                Title = TaskTitle,
                Description = Description,
                DueDate = DueDate,
                Priority = Priority,
                IsCompleted = IsCompleted
            };

            await _database.SaveTaskAsync(task);
            await Shell.Current.GoToAsync("..");
        }

        private async Task Cancel()
        {
            await _audio.PlayClickSound();
            await Shell.Current.GoToAsync("..");
        }
    }
}