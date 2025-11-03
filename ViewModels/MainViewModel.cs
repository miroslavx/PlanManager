using System.Collections.ObjectModel;
using System.Windows.Input;
using PlanManager.Models;
using PlanManager.Services;
using PlanManager.Views;

namespace PlanManager.ViewModels
{
    public class MainViewModel : BaseViewModel
    {
        private readonly DatabaseService _database;
        private readonly AudioService _audio;
        private ObservableCollection<TodoTask> _tasks = new();
        private TodoTask? _selectedTask;

        public ObservableCollection<TodoTask> Tasks
        {
            get => _tasks;
            set => SetProperty(ref _tasks, value);
        }

        public TodoTask? SelectedTask
        {
            get => _selectedTask;
            set
            {
                SetProperty(ref _selectedTask, value);
                if (value != null)
                {
                    OpenTaskDetailCommand.Execute(value);
                    SelectedTask = null; // Сброс выбора
                }
            }
        }

        public ICommand LoadTasksCommand { get; }
        public ICommand AddTaskCommand { get; }
        public ICommand OpenTaskDetailCommand { get; }
        public ICommand DeleteTaskCommand { get; }
        public ICommand ToggleCompleteCommand { get; }
        public ICommand OpenSettingsCommand { get; }

        public MainViewModel(DatabaseService database, AudioService audio)
        {
            _database = database;
            _audio = audio;

            LoadTasksCommand = new Command(async () => await LoadTasks());
            AddTaskCommand = new Command(async () => await AddTask());
            OpenTaskDetailCommand = new Command<TodoTask>(async (task) => await OpenTaskDetail(task));
            DeleteTaskCommand = new Command<TodoTask>(async (task) => await DeleteTask(task));
            ToggleCompleteCommand = new Command<TodoTask>(async (task) => await ToggleComplete(task));
            OpenSettingsCommand = new Command(async () => await OpenSettings());

            LoadTasksCommand.Execute(null);
        }

        private async Task LoadTasks()
        {
            if (IsBusy)
                return;

            IsBusy = true;

            try
            {
                var sortOrder = Preferences.Get("sort_order", "Date");
                var tasks = await _database.GetTasksSortedAsync(sortOrder);
                Tasks = new ObservableCollection<TodoTask>(tasks);
            }
            catch (Exception ex)
            {
                await Application.Current!.MainPage!.DisplayAlert("Ошибка", ex.Message, "OK");
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task AddTask()
        {
            await _audio.PlayClickSound();
            await Shell.Current.GoToAsync(nameof(TaskDetailPage));
        }

        private async Task OpenTaskDetail(TodoTask task)
        {
            if (task == null)
                return;

            await _audio.PlayClickSound();
            await Shell.Current.GoToAsync($"{nameof(TaskDetailPage)}?TaskId={task.Id}");
        }

        private async Task DeleteTask(TodoTask task)
        {
            await _audio.PlayClickSound();

            bool confirm = await Application.Current!.MainPage!.DisplayAlert(
                "Удалить",
                $"Удалить задачу \"{task.Title}\"?",
                "Да",
                "Нет");

            if (confirm)
            {
                await _database.DeleteTaskAsync(task);
                await LoadTasks();
            }
        }

        private async Task ToggleComplete(TodoTask task)
        {
            await _audio.PlayClickSound();
            task.IsCompleted = !task.IsCompleted;
            await _database.SaveTaskAsync(task);
            await LoadTasks();
        }

        private async Task OpenSettings()
        {
            await _audio.PlayClickSound();
            await Shell.Current.GoToAsync(nameof(SettingsPage));
        }
    }
}