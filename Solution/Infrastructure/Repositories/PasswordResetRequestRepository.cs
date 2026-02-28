using Application.Interfaces;
using Domain.Entities;
using Infrastructure.Data;

namespace Infrastructure.Repositories;

public class PasswordResetRequestRepository : IPasswordResetRequestRepository
{
    private readonly AppDbContext _context;

    public PasswordResetRequestRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(PasswordResetRequest request, CancellationToken cancellationToken = default)
    {
        _context.PasswordResetRequests.Add(request);
        await _context.SaveChangesAsync(cancellationToken);
    }
}
