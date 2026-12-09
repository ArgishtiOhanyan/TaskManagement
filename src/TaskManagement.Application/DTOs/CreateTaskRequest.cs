using System.ComponentModel.DataAnnotations;
using TaskManagement.Domain.Entities;

namespace TaskManagement.Application.DTOs;

/// <summary>Payload for creating a task.</summary>
public sealed record CreateTaskRequest
{
    /// <summary>Task title.</summary>
    [Required, MaxLength(TaskItem.TitleMaxLength)]
    public required string Title { get; init; }

    /// <summary>Optional task description.</summary>
    [MaxLength(TaskItem.DescriptionMaxLength)]
    public string? Description { get; init; }
}
