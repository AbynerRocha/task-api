using TaskManage.DTO;
using TaskManage.Enums;

namespace TaskManage.Models;

public class TaskModel
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime Deadline { get; set; }
    public PriorityEnum Priority { get; set; }
    public bool Concluded { get; set; }

    public void UpdateFrom(UpdateTaskDTO dto)
    {
        Title = dto.Title;
        Description = dto.Description;
        Deadline = dto.Deadline;
        Priority = dto.Priority;    
    }
}