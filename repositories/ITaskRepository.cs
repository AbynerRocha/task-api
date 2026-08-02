using TaskManage.DTO;
using TaskManage.Models;

namespace TaskManage.Repositories;

public interface ITaskRepository
{
    Task<TaskModel?> GetTaskByIdAsync(int id);
    Task<bool> ExistsAsync(int id);
    Task<List<TaskModel>> GetAllTasksAsync(GetAllTasksDTO filters);
    Task<TaskModel> CreateAsync(TaskModel task);
    Task UpdateAsync(TaskModel task);
    Task DeleteAsync(int id);
}