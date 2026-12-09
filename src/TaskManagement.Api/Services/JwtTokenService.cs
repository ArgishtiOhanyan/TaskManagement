using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;
using TaskManagement.Api.Contracts;

namespace TaskManagement.Api.Services;

public sealed class JwtTokenService(
    IConfiguration configuration,
    SymmetricSecurityKey signingKey)
{
    public AuthResponse CreateToken(Guid userId, string email)
    {
        var expiresAt = DateTimeOffset.UtcNow.AddMinutes(
            configuration.GetValue<int>("Jwt:AccessTokenMinutes"));
        var token = new JwtSecurityToken(
            issuer: configuration["Jwt:Issuer"] ?? "TaskManagement.Api",
            audience: configuration["Jwt:Audience"] ?? "TaskManagement.Client",
            claims:
            [
                new Claim(JwtRegisteredClaimNames.Sub, userId.ToString()),
                new Claim(JwtRegisteredClaimNames.Email, email),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            ],
            expires: expiresAt.UtcDateTime,
            signingCredentials: new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256));

        return new AuthResponse(
            new JwtSecurityTokenHandler().WriteToken(token),
            expiresAt,
            userId,
            email);
    }
}
