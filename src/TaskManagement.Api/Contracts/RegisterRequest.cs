using System.ComponentModel.DataAnnotations;

namespace TaskManagement.Api.Contracts;

/// <summary>Credentials for creating a user account.</summary>
public sealed record RegisterRequest
{
    /// <summary>User email address.</summary>
    [Required, EmailAddress, MaxLength(256)]
    public required string Email { get; init; }

    /// <summary>Password with at least eight characters, including upper/lowercase letters, a digit, and a symbol.</summary>
    [Required, MinLength(8)]
    public required string Password { get; init; }
}
