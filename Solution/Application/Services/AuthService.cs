using Application.Interfaces;
using Application.Models;
using Domain.Entities;

namespace Application.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly ITenantRepository _tenantRepository;
    private readonly IPasswordResetRequestRepository _passwordResetRequestRepository;
    private readonly ITokenGenerator _tokenGenerator;

    public AuthService(
        IUserRepository userRepository,
        ITenantRepository tenantRepository,
        IPasswordResetRequestRepository passwordResetRequestRepository,
        ITokenGenerator tokenGenerator)
    {
        _userRepository = userRepository;
        _tenantRepository = tenantRepository;
        _passwordResetRequestRepository = passwordResetRequestRepository;
        _tokenGenerator = tokenGenerator;
    }

    public async Task<LoginResult?> LoginAsync(string username, string password, CancellationToken cancellationToken = default)
    {
        var user = await _userRepository.ValidateUserAsync(username, password, cancellationToken: cancellationToken);
        if (user is null)
        {
            return null;
        }

        var tenants = await _tenantRepository.GetTenantsByUserAsync(user.Id, cancellationToken);
        var token = _tokenGenerator.GenerateToken(user);

        return new LoginResult
        {
            Name = user.Name,
            Email = user.Email,
            Token = token,
            Tenants = tenants.Select(t => new TenantResult
            {
                TenantId = t.Id,
                TenantName = t.Name
            }).ToList()
        };
    }

    public async Task<bool> ChangePasswordAsync(string username, string currentPassword, string newPassword, int tenantId, CancellationToken cancellationToken = default)
    {
        var user = await _userRepository.ValidateUserAsync(username, currentPassword, tenantId, cancellationToken);
        if (user is null)
        {
            return false;
        }

        await _userRepository.UpdatePasswordAsync(user, newPassword, cancellationToken);
        return true;
    }

    public async Task<string> ForgotPasswordAsync(string usernameOrEmail, CancellationToken cancellationToken = default)
    {
        var resetCode = Random.Shared.Next(100000, 999999).ToString();

        var request = new PasswordResetRequest
        {
            UsernameOrEmail = usernameOrEmail,
            ResetCode = resetCode,
            RequestedAtUtc = DateTime.UtcNow
        };

        await _passwordResetRequestRepository.AddAsync(request, cancellationToken);
        return resetCode;
    }
}
