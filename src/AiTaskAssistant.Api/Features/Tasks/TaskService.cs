namespace AiTaskAssistant.Api.Features.Tasks;

using AiTaskAssistant.Api.Data;
using AiTaskAssistant.Api.Features.Tasks.Contracts;
using AiTaskAssistant.Api.Models;

public sealed class TaskService
{
    private readonly AppDbContext _dbContext;


    public TaskService(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<TaskResponse> CreateAsync(CreateTaskRequest request, CancellationToken cancellationToken = default)
    {
        TaskItem taskItem = new()
        {
            Id = Guid.NewGuid(),
            Title = request.Title.Trim(),
            Description = request.Description,
            Priority = request.Priority ?? TaskPriority.Medium,
            IsCompleted = false,
            CreatedAtUtc = DateTime.UtcNow
        };

        _dbContext.Tasks.Add(taskItem);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return new TaskResponse
        {
            Id = taskItem.Id,
            Title = taskItem.Title,
            Description = taskItem.Description,
            Priority = taskItem.Priority,
            IsCompleted = taskItem.IsCompleted,
            CreatedAtUtc = taskItem.CreatedAtUtc,
            CompletedAtUtc = taskItem.CompletedAtUtc,
            ActualMinutes = taskItem.ActualMinutes,
            Notes = taskItem.Notes
        };

    }
}