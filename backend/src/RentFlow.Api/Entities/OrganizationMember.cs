using System.Collections.Generic;

namespace RentFlow.Api.Entities;

public class OrganizationMember : AuditableEntity
{
    public Guid UserId { get; set; }
    public string Role { get; set; } = "manager";
    public DateTime JoinedAt { get; set; }
    public Organization? Organization { get; set; }
    public User? User { get; set; }
}
