using TaskManage.Enums;

namespace TaskManage.Errors;
public static class TaskError
{
    public static Error TaskNotFound { get; } = new ("TaskNotFound", EErrors.NotFound, "Não foi possível encontrar essa tarefa.");
}

public record Error(string Id, EErrors Type, string description);
