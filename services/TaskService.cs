using TaskManage.DTO;
using TaskManage.Models;
using TaskManage.Repositories;

namespace TaskManage.Services;

public class TaskService : ITaskService
{
    private readonly ITaskRepository _taskRepository;

    public TaskService(ITaskRepository taskRepository)
    {
        _taskRepository = taskRepository;
    }

    public async Task<TaskModel> CreateAsync(CreateTaskDTO task)
    {
        if (string.IsNullOrWhiteSpace(task.Title))
        {
            throw new ArgumentException("O título é necessário.");
        }
        else if (task.Title.Length < 3 || task.Title.Length > 100)
        {
            throw new ArgumentException("O título apenas pode conter entre 3 e 100 caractéres.");
        } else if(task.Deadline < DateTime.Now)
        {
            throw new ArgumentException("A data limite não pode ser menor que a data atual.");
        }

        return await _taskRepository.CreateAsync(new TaskModel
        {
            Title = task.Title,
            Description = task.Description,
            CreatedAt = DateTime.Now,
            Deadline = task.Deadline,
            Priority = task.Priority,
            Concluded = false
        });
    }

    public async Task DeleteAsync(int id)
    {
        if (id <= 0)
        {
            throw new ArgumentException("ID inválido.");
        }

        var task = await _taskRepository.ExistsAsync(id);

        if (task is not true)
        {
            throw new KeyNotFoundException("Tarefa não encontrada.");
        }

        await _taskRepository.DeleteAsync(id);
    }

    public async Task<List<TaskModel>> GetAllTasksAsync(GetAllTasksDTO filters)
    {   
        return await _taskRepository.GetAllTasksAsync(filters);
    }

    public async Task<TaskModel> GetTaskByIdAsync(int id)
    {
        if (id <= 0)
        {
            throw new ArgumentException("ID inválido.");
        }

        var task = await _taskRepository.GetTaskByIdAsync(id);

        if (task is null)
        {
            throw new KeyNotFoundException("Tarefa não encontrada.");
        }

        return task;
    }

    public async Task UpdateAsync(UpdateTaskDTO task)
    {
        var existingTask = await _taskRepository.GetTaskByIdAsync(task.Id);

        if (existingTask is null)
        {
            throw new KeyNotFoundException("Tarefa não encontrada.");
        }

        if(existingTask.Concluded)
        {
            throw new InvalidOperationException("Apenas é possível alterar tarefas abertas.");
        }
    
        existingTask.UpdateFrom(task);

        await _taskRepository.UpdateAsync(existingTask);
    }

    public async Task ConcludeAsync(int id)
    {
        if (id <= 0)
        {
            throw new ArgumentException("ID inválido.");
        }

        var taskExists = await _taskRepository.GetTaskByIdAsync(id);

        if (taskExists is null)
        {
            throw new KeyNotFoundException("Tarefa não encontrada.");
        }
        else if(taskExists.Concluded is not false)
        {
            throw new InvalidOperationException("A tarefa precisa estar não concluída para prosseguir.");
        }

        taskExists.Concluded = true;

        await _taskRepository.UpdateAsync(taskExists);
    }

    public async Task ReopenAsync(int id)
    {
        var taskExists = await _taskRepository.GetTaskByIdAsync(id);

        if (taskExists is null)
        {
            throw new KeyNotFoundException("Tarefa não encontrada.");
        } 
        else if(taskExists.Concluded is not true)
        {
            throw new InvalidOperationException("A tarefa precisa estar concluída para prosseguir.");
        }

        taskExists.Concluded = false;

        await _taskRepository.UpdateAsync(taskExists);
    }
}