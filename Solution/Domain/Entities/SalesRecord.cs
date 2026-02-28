using Domain.ValueObjects;

namespace Domain.Entities;

public class SalesRecord : ITenantEntity
{
    public int Id { get; set; }
    public string Description { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public int TenantId { get; set; }

    public Tenant? Tenant { get; set; }
}
