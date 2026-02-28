using Domain.Entities;

namespace Infrastructure.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext context)
    {
        if (context.Tenants.Any())
        {
            return;
        }

        var tenantA = new Tenant { Name = "Tenant A - Ventas" };
        var tenantB = new Tenant { Name = "Tenant B - Facturacion" };

        context.Tenants.AddRange(tenantA, tenantB);
        await context.SaveChangesAsync();

        var users = new List<User>
        {
            new()
            {
                Username = "adminA",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("AdminA123!"),
                Name = "Administrador Tenant A",
                Email = "adminA@tenant.local",
                Role = "Admin",
                TenantId = tenantA.Id
            },
            new()
            {
                Username = "userA",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("UserA123!"),
                Name = "Usuario Tenant A",
                Email = "userA@tenant.local",
                Role = "User",
                TenantId = tenantA.Id
            },
            new()
            {
                Username = "adminB",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("AdminB123!"),
                Name = "Administrador Tenant B",
                Email = "adminB@tenant.local",
                Role = "Admin",
                TenantId = tenantB.Id
            }
        };

        context.Users.AddRange(users);

        context.SalesRecords.AddRange(
            new SalesRecord
            {
                Description = "Venta inicial tenant A",
                Amount = 2500.00m,
                CreatedAtUtc = DateTime.UtcNow.AddDays(-2),
                TenantId = tenantA.Id
            },
            new SalesRecord
            {
                Description = "Venta recurrente tenant A",
                Amount = 430.00m,
                CreatedAtUtc = DateTime.UtcNow.AddDays(-1),
                TenantId = tenantA.Id
            },
            new SalesRecord
            {
                Description = "Factura tenant B",
                Amount = 1999.99m,
                CreatedAtUtc = DateTime.UtcNow.AddDays(-1),
                TenantId = tenantB.Id
            }
        );

        await context.SaveChangesAsync();
    }
}
