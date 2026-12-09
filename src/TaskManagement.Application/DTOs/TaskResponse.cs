namespace TaskManagement.Application.DTOs;

/// <summary>Task details returned by the API.</summary>
/// <param name="Id">Task identifier.</param>
/// <param name="Title">Task title.</param>
/// <param name="Description">Task description.</param>
/// <param name="IsCompleted">Whether the task is complete.</param>
/// <param name="CreatedAt">Time the task was created.</param>
public sealed record TaskResponse(
    Guid Id,
    string Title,
    string Description,
    bool IsCompleted,
    DateTimeOffset CreatedAt);
