using Microsoft.EntityFrameworkCore;
using TaskManage.DTO;
using TaskManage.Models;

namespace TaskManage.Repositories;

public class TaskRepository : ITaskRepository
{
    private readonly DatabaseContext _context;
    public TaskRepository(DatabaseContext context)
    {
        _context = context;
    }

    public async Task<TaskModel> CreateAsync(TaskModel task)
    {
        await _context.Tasks.AddAsync(task);
        await _context.SaveChangesAsync();

        return task;
    }

    public async Task DeleteAsync(int id)
    {
        var task = await GetTaskByIdAsync(id);

        if (task != null)
        {
            _context.Tasks.Remove(task);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<List<TaskModel>> GetAllTasksAsync(GetAllTasksDTO filters)
    {
        var query = _context.Tasks.AsQueryable();

        if (filters.Priority.HasValue)
        {
            query = query.Where(t => t.Priority == filters.Priority.Value);
        }

        if (filters.Concluded.HasValue)
        {
            query = query.Where(t => t.Concluded == filters.Concluded.Value);
        }

        if (filters.Deadline.HasValue)
        {

            Console.WriteLine($"Data: {filters.Deadline.Value.ToString()}");
            var startOfDay = filters.Deadline.Value.Date;
            var endOfDay = startOfDay.AddDays(1);

            query = query.Where(t => t.Deadline.Date >= startOfDay && t.Deadline <= endOfDay);
        }

        return await query.ToListAsync();
    }

    public async Task<TaskModel?> GetTaskByIdAsync(int id)
    {
        return await _context.Tasks.FindAsync(id);
    }

    public async Task UpdateAsync(TaskModel task)
    {
        _context.Tasks.Update(task);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> ExistsAsync(int id)
    {
        var user = await GetTaskByIdAsync(id);

        return user is not null;
    }
}