namespace RentFlow.Api.DTOs;

public class MeResponseDto
{
    public Guid UserId { get; set; }
    public string Auth0Id { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public List<OrgMembershipDto> Orgs { get; set; } = new();
}

public class OrgMembershipDto
{
    public Guid OrgId { get; set; }
    public string Role { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
}
