using System.ComponentModel.DataAnnotations;

namespace TaskManagement.Api.Contracts;

/// <summary>Credentials for signing in to an account.</summary>
public sealed record LoginRequest
{
    /// <summary>User email address.</summary>
    [Required, EmailAddress]
    public required string Email { get; init; }

    /// <summary>User password.</summary>
    [Required]
    public required string Password { get; init; }
}
