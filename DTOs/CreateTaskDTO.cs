using TaskManage.Enums;

namespace TaskManage.DTO;

public class CreateTaskDTO
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime Deadline { get; set; }
    public PriorityEnum Priority { get; set; }
}
