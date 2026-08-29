namespace RentFlow.Api.Entities;

public class Tenant : AuditableEntity
{
    public string Name { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Nid { get; set; }
    public string? Address { get; set; }
    public Organization? Organization { get; set; }
}
