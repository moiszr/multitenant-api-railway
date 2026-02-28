using Domain.ValueObjects;

namespace Domain.Entities;

public class User : ITenantEntity
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = "User";
    public int TenantId { get; set; }

    public Tenant? Tenant { get; set; }
}
