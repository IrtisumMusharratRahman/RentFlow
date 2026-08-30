using System.ComponentModel.DataAnnotations;

namespace RentFlow.Api.DTOs;

public class CreateOrganizationDto
{
    [Required]
    [StringLength(200, MinimumLength = 1)]
    public string Name { get; set; } = string.Empty;
}

public class OrganizationResponseDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}

public class AddMemberDto
{
    [StringLength(255)]
    public string? Email { get; set; }

    [StringLength(255)]
    public string? Auth0Id { get; set; }

    public Guid? UserId { get; set; }
}

public class MemberResponseDto
{
    public Guid UserId { get; set; }
    public string Email { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public DateTime JoinedAt { get; set; }
}
