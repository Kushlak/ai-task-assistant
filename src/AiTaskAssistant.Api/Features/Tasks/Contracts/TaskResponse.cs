namespace AiTaskAssistant.Api.Features.Tasks.Contracts;

using AiTaskAssistant.Api.Models;

public sealed class TaskResponse
{
    public Guid Id {get; set;}
    public string Title {get; set;} = string.Empty;
    public string? Description {get; set;}
    public TaskPriority Priority {get; set;}
    public bool IsCompleted {get; set;}
    public DateTime CreatedAtUtc {get; set;}
    public DateTime? CompletedAtUtc {get; set;}
    public int? ActualMinutes {get; set;}
    public string? Notes {get; set;}
}