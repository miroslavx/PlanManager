using SQLite;
using PlanManager.Models;

namespace PlanManager.Services
{
    public class DatabaseService
    {
        private SQLiteAsyncConnection? _database;

        private async Task InitAsync()
        {
            if (_database != null)
                return;

            var dbPath = Path.Combine(FileSystem.AppDataDirectory, "tasks.db3");
            _database = new SQLiteAsyncConnection(dbPath);
            await _database.CreateTableAsync<TodoTask>();
        }

        public async Task<List<TodoTask>> GetTasksAsync()
        {
            await InitAsync();
            return await _database!.Table<TodoTask>().ToListAsync();
        }

        public async Task<TodoTask?> GetTaskByIdAsync(int id)
        {
            await InitAsync();
            return await _database!.Table<TodoTask>()
                .Where(t => t.Id == id)
                .FirstOrDefaultAsync();
        }

        public async Task<int> SaveTaskAsync(TodoTask task)
        {
            await InitAsync();
            if (task.Id != 0)
                return await _database!.UpdateAsync(task);
            else
                return await _database!.InsertAsync(task);
        }

        public async Task<int> DeleteTaskAsync(TodoTask task)
        {
            await InitAsync();
            return await _database!.DeleteAsync(task);
        }

        public async Task<List<TodoTask>> GetTasksSortedAsync(string sortOrder)
        {
            await InitAsync();

            return sortOrder switch
            {
                "Priority" => await _database!.Table<TodoTask>()
                    .OrderBy(t => t.Priority)
                    .ThenBy(t => t.DueDate)
                    .ToListAsync(),
                "Title" => await _database!.Table<TodoTask>()
                    .OrderBy(t => t.Title)
                    .ToListAsync(),
                _ => await _database!.Table<TodoTask>()
                    .OrderBy(t => t.DueDate)
                    .ToListAsync()
            };
        }
    }
}