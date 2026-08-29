using System.Collections.Generic;

namespace RentFlow.Api.Entities;

public class User : EntityBase
{
    public string Auth0Id { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public DateTime? DeletedAt { get; set; }
    public ICollection<OrganizationMember> Memberships { get; set; } = new List<OrganizationMember>();
}
