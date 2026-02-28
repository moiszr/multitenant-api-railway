using Application.Interfaces;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class TenantRepository : ITenantRepository
{
    private readonly AppDbContext _context;

    public TenantRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<Tenant>> GetTenantsByUserAsync(int userId, CancellationToken cancellationToken = default)
    {
        var tenant = await _context.Users
            .Where(u => u.Id == userId)
            .Select(u => u.Tenant)
            .FirstOrDefaultAsync(cancellationToken);

        if (tenant is null)
        {
            return Array.Empty<Tenant>();
        }

        return new[] { tenant };
    }
}
