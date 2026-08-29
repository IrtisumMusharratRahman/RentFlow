using System.Collections.Generic;

namespace RentFlow.Api.Entities;

public class Property : AuditableEntity
{
    public Guid PortfolioId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string? Details { get; set; }
    public Portfolio? Portfolio { get; set; }
    public Organization? Organization { get; set; }
}
