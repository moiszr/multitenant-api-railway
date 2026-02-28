using Domain.Entities;

namespace Application.Interfaces;

public interface ITenantRepository
{
    Task<IReadOnlyList<Tenant>> GetTenantsByUserAsync(int userId, CancellationToken cancellationToken = default);
}
