namespace TaskManagement.Api.Contracts;

/// <summary>Access token returned after successful registration or sign-in.</summary>
public sealed record AuthResponse(
    string AccessToken,
    DateTimeOffset ExpiresAt,
    Guid UserId,
    string Email);
