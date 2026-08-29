using System.Collections.Generic;

namespace RentFlow.Api.Entities;

public class Portfolio : AuditableEntity
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public ICollection<Property> Properties { get; set; } = new List<Property>();
}
