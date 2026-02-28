using Domain.Entities;

namespace Application.Interfaces;

public interface IUserRepository
{
    Task<User?> ValidateUserAsync(string username, string password, int? tenantId = null, CancellationToken cancellationToken = default);
    Task<User?> FindByUsernameOrEmailAsync(string usernameOrEmail, CancellationToken cancellationToken = default);
    Task UpdatePasswordAsync(User user, string newPassword, CancellationToken cancellationToken = default);
}
