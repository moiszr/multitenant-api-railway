using Domain.Entities;

namespace Application.Interfaces;

public interface IPasswordResetRequestRepository
{
    Task AddAsync(PasswordResetRequest request, CancellationToken cancellationToken = default);
}
