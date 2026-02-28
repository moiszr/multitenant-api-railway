namespace Domain.Entities;

public class Tenant
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    public ICollection<User> Users { get; set; } = new List<User>();
    public ICollection<SalesRecord> SalesRecords { get; set; } = new List<SalesRecord>();
}
