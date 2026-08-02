using TaskManage.Enums;

namespace TaskManage.DTO;

public class UpdateTaskDTO
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime CreatedAt { get; }
    public DateTime Deadline { get; set; }
    public PriorityEnum Priority { get; set; }
    public bool Concluded { get; set; }
}
