namespace AiTaskAssistant.Api.Features.Tasks.Contracts;

using AiTaskAssistant.Api.Models;
using System.ComponentModel.DataAnnotations;

public sealed class CreateTaskRequest
{
    [Required]
    [StringLength(200)]
    public string Title {get; set;}  = string.Empty;

    [StringLength(1000)]
    public string? Description {get; set;}

    [EnumDataType(typeof(TaskPriority))]
    public TaskPriority? Priority {get; set;}
}