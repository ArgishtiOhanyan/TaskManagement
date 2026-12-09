using System.ComponentModel.DataAnnotations;
using TaskManagement.Domain.Entities;

namespace TaskManagement.Application.DTOs;

/// <summary>Payload for changing a task title.</summary>
public sealed record UpdateTaskRequest
{
    /// <summary>New task title.</summary>
    [Required, MaxLength(TaskItem.TitleMaxLength)]
    public required string Title { get; init; }
}
