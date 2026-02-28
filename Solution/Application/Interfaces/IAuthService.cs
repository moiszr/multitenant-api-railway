using Application.Models;

namespace Application.Interfaces;

public interface IAuthService
{
    Task<LoginResult?> LoginAsync(string username, string password, CancellationToken cancellationToken = default);
    Task<bool> ChangePasswordAsync(string username, string currentPassword, string newPassword, int tenantId, CancellationToken cancellationToken = default);
    Task<string> ForgotPasswordAsync(string usernameOrEmail, CancellationToken cancellationToken = default);
}
