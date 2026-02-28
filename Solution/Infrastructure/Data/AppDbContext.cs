using Application.Interfaces;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data;

public class AppDbContext : DbContext
{
    private readonly ITenantProvider _tenantProvider;

    public AppDbContext(DbContextOptions<AppDbContext> options, ITenantProvider tenantProvider)
        : base(options)
    {
        _tenantProvider = tenantProvider;
    }

    public DbSet<Tenant> Tenants => Set<Tenant>();
    public DbSet<User> Users => Set<User>();
    public DbSet<SalesRecord> SalesRecords => Set<SalesRecord>();
    public DbSet<PasswordResetRequest> PasswordResetRequests => Set<PasswordResetRequest>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Tenant>(entity =>
        {
            entity.ToTable("Tenants");
            entity.HasKey(t => t.Id);
            entity.Property(t => t.Name).HasMaxLength(120).IsRequired();
            entity.HasIndex(t => t.Name).IsUnique();
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("Users");
            entity.HasKey(u => u.Id);
            entity.Property(u => u.Username).HasMaxLength(80).IsRequired();
            entity.Property(u => u.PasswordHash).HasMaxLength(200).IsRequired();
            entity.Property(u => u.Name).HasMaxLength(120).IsRequired();
            entity.Property(u => u.Email).HasMaxLength(180).IsRequired();
            entity.Property(u => u.Role).HasMaxLength(50).IsRequired();

            entity.HasIndex(u => new { u.TenantId, u.Username }).IsUnique();
            entity.HasIndex(u => new { u.TenantId, u.Email }).IsUnique();

            entity.HasOne(u => u.Tenant)
                .WithMany(t => t.Users)
                .HasForeignKey(u => u.TenantId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasQueryFilter(u => _tenantProvider.TenantId == null || u.TenantId == _tenantProvider.TenantId);
        });

        modelBuilder.Entity<SalesRecord>(entity =>
        {
            entity.ToTable("SalesRecords");
            entity.HasKey(s => s.Id);
            entity.Property(s => s.Description).HasMaxLength(200).IsRequired();
            entity.Property(s => s.Amount).HasColumnType("decimal(18,2)");
            entity.Property(s => s.CreatedAtUtc).IsRequired();

            entity.HasOne(s => s.Tenant)
                .WithMany(t => t.SalesRecords)
                .HasForeignKey(s => s.TenantId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasQueryFilter(s => _tenantProvider.TenantId == null || s.TenantId == _tenantProvider.TenantId);
        });

        modelBuilder.Entity<PasswordResetRequest>(entity =>
        {
            entity.ToTable("PasswordResetRequests");
            entity.HasKey(p => p.Id);
            entity.Property(p => p.UsernameOrEmail).HasMaxLength(180).IsRequired();
            entity.Property(p => p.ResetCode).HasMaxLength(20).IsRequired();
            entity.Property(p => p.RequestedAtUtc).IsRequired();
        });
    }
}
