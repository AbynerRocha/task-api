using TaskManage.DTO;
using TaskManage.Models;

namespace TaskManage.Services;

public interface ITaskService
{
    Task<TaskModel> CreateAsync(CreateTaskDTO task);
    Task DeleteAsync(int id);
    Task<List<TaskModel>> GetAllTasksAsync(GetAllTasksDTO filters);
    Task<TaskModel> GetTaskByIdAsync(int id);
    Task ConcludeAsync(int id);
    Task ReopenAsync(int id);
    Task UpdateAsync(UpdateTaskDTO task);
}
