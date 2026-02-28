namespace Application.Models;

public class LoginResult
{
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Token { get; set; } = string.Empty;
    public IReadOnlyList<TenantResult> Tenants { get; set; } = Array.Empty<TenantResult>();
}

public class TenantResult
{
    public int TenantId { get; set; }
    public string TenantName { get; set; } = string.Empty;
}
