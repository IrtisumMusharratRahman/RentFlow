using System.ComponentModel.DataAnnotations;

namespace RentFlow.Api.DTOs;

public class CreateTenantDto
{
    [Required]
    [StringLength(200, MinimumLength = 1)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [StringLength(20, MinimumLength = 1)]
    public string Phone { get; set; } = string.Empty;

    [StringLength(255)]
    public string? Email { get; set; }

    [StringLength(50)]
    public string? Nid { get; set; }

    [StringLength(500)]
    public string? Address { get; set; }
}

public class UpdateTenantDto
{
    [Required]
    [StringLength(200, MinimumLength = 1)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [StringLength(20, MinimumLength = 1)]
    public string Phone { get; set; } = string.Empty;

    [StringLength(255)]
    public string? Email { get; set; }

    [StringLength(50)]
    public string? Nid { get; set; }

    [StringLength(500)]
    public string? Address { get; set; }
}

public class TenantResponseDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Nid { get; set; }
    public string? Address { get; set; }
    public DateTime CreatedAt { get; set; }
}
