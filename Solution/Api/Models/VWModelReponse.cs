namespace Api.Models;

public class TokenDto
{
    public string Token { get; set; } = string.Empty;
}

public class TenantDto
{
    public int TenantId { get; set; }
    public string TenantName { get; set; } = string.Empty;
}

public class UserLoginResponse
{
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public List<TenantDto> Tenants { get; set; } = new();
    public TokenDto Token { get; set; } = new();
}

public class VWModelResponse<T>
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public T? Data { get; set; }
}
