namespace TaskManagement.Api.Contracts;

/// <summary>Identity of the currently authenticated user.</summary>
public sealed record CurrentUserResponse(Guid Id, string Email);
