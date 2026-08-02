using TaskManage.Enums;

namespace TaskManage.DTO;

public class GetAllTasksDTO
{
    public bool? Concluded { get; set; }
    public PriorityEnum? Priority { get; set; }
    public DateTime? Deadline { get; set; }

}
