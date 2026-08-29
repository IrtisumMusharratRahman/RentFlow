using System.Collections.Generic;

namespace RentFlow.Api.Entities;

public class Organization : EntityBase, IHasCreatedBy
{
    public string Name { get; set; } = string.Empty;
    public Guid? CreatedBy { get; set; }
    public ICollection<OrganizationMember> Members { get; set; } = new List<OrganizationMember>();
    public ICollection<Portfolio> Portfolios { get; set; } = new List<Portfolio>();
}
