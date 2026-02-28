using Application.Interfaces;
using Domain.Entities;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Infrastructure.Security;

public class JwtTokenGenerator : ITokenGenerator
{
    private readonly IConfiguration _configuration;

    public JwtTokenGenerator(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public string GenerateToken(User user)
    {
        var key = ResolveSetting("JWT_Key", "Jwt:Key")
                  ?? throw new InvalidOperationException("JWT key is not configured.");

        var issuer = ResolveSetting("JWT_Issuer", "Jwt:Issuer") ?? "ACT06.Api";
        var audience = ResolveSetting("JWT_Audience", "Jwt:Audience") ?? "ACT06.Client";
        var minutesRaw = ResolveSetting("JWT_Minutes", "Jwt:Minutes") ?? "120";
        var minutes = int.TryParse(minutesRaw, out var parsedMinutes) ? parsedMinutes : 120;

        var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
        var credentials = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(ClaimTypes.Name, user.Username),
            new Claim("username", user.Username),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Role, user.Role),
            new Claim("tenantId", user.TenantId.ToString())
        };

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(minutes),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    private string? ResolveSetting(string envVariableName, string configKey)
    {
        return Environment.GetEnvironmentVariable(envVariableName)
            ?? _configuration[configKey];
    }
}
