using TaskManagement.Application.DTOs;

namespace TaskManagement.Application;

public interface ITaskService
{
    Task<IReadOnlyList<TaskResponse>> GetAllAsync(Guid userId, CancellationToken cancellationToken);
    Task<TaskResponse?> GetByIdAsync(Guid id, Guid userId, CancellationToken cancellationToken);
    Task<TaskResponse> CreateAsync(
        Guid userId,
        CreateTaskRequest request,
        CancellationToken cancellationToken);
    Task<TaskResponse?> UpdateTitleAsync(
        Guid id,
        Guid userId,
        UpdateTaskRequest request,
        CancellationToken cancellationToken);
    Task<TaskResponse?> CompleteAsync(Guid id, Guid userId, CancellationToken cancellationToken);
    Task<bool> DeleteAsync(Guid id, Guid userId, CancellationToken cancellationToken);
}