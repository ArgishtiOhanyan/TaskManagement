using TaskManagement.Application.DTOs;
using TaskManagement.Application.Interfaces;
using TaskManagement.Domain.Entities;

namespace TaskManagement.Application.Services;

public sealed class TaskService(ITaskRepository taskRepository) : ITaskService
{
    public async Task<IReadOnlyList<TaskResponse>> GetAllAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        var tasks = await taskRepository.GetAllAsync(userId, cancellationToken);
        return tasks.Select(ToResponse).ToArray();
    }

    public async Task<TaskResponse?> GetByIdAsync(
        Guid id,
        Guid userId,
        CancellationToken cancellationToken)
    {
        var task = await taskRepository.GetByIdAsync(id, userId, cancellationToken);
        return task is null ? null : ToResponse(task);
    }

    public async Task<TaskResponse> CreateAsync(
        Guid userId,
        CreateTaskRequest request,
        CancellationToken cancellationToken)
    {
        var task = new TaskItem(userId, request.Title, request.Description ?? string.Empty);
        await taskRepository.AddAsync(task, cancellationToken);
        return ToResponse(task);
    }

    public async Task<TaskResponse?> UpdateTitleAsync(
        Guid id,
        Guid userId,
        UpdateTaskRequest request,
        CancellationToken cancellationToken)
    {
        var task = await taskRepository.GetByIdAsync(id, userId, cancellationToken);
        if (task is null)
        {
            return null;
        }

        task.UpdateTitle(request.Title);
        await taskRepository.SaveChangesAsync(cancellationToken);
        return ToResponse(task);
    }

    public async Task<TaskResponse?> CompleteAsync(
        Guid id,
        Guid userId,
        CancellationToken cancellationToken)
    {
        var task = await taskRepository.GetByIdAsync(id, userId, cancellationToken);
        if (task is null)
        {
            return null;
        }

        task.Complete();
        await taskRepository.SaveChangesAsync(cancellationToken);
        return ToResponse(task);
    }

    public async Task<bool> DeleteAsync(
        Guid id,
        Guid userId,
        CancellationToken cancellationToken)
    {
        var task = await taskRepository.GetByIdAsync(id, userId, cancellationToken);
        if (task is null)
        {
            return false;
        }

        await taskRepository.DeleteAsync(task, cancellationToken);
        return true;
    }

    private static TaskResponse ToResponse(TaskItem task) =>
        new(task.Id, task.Title, task.Description, task.IsCompleted, task.CreatedAt);
}
