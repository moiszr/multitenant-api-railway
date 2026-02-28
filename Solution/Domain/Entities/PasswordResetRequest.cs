namespace Domain.Entities;

public class PasswordResetRequest
{
    public int Id { get; set; }
    public string UsernameOrEmail { get; set; } = string.Empty;
    public string ResetCode { get; set; } = string.Empty;
    public DateTime RequestedAtUtc { get; set; }
}
