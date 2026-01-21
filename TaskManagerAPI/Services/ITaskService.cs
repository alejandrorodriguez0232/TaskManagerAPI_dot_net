using System.Collections.Generic;
using System.Threading.Tasks;
using TaskManagerAPI.Models;

namespace TaskManagerAPI.Services
{
    public interface ITaskService
    {
        Task<IEnumerable<TaskResponse>> GetAllTasksAsync();
        Task<TaskResponse?> GetTaskByIdAsync(int id);
        Task<TaskResponse> CreateTaskAsync(TaskRequest request);
        Task<TaskResponse?> UpdateTaskAsync(int id, TaskRequest request);
        Task<bool> DeleteTaskAsync(int id);
        Task<bool> ToggleTaskCompletionAsync(int id);
    }
}
