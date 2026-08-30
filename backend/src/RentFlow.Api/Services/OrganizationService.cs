using Microsoft.EntityFrameworkCore;
using RentFlow.Api.Common;
using RentFlow.Api.Data;
using RentFlow.Api.DTOs;
using RentFlow.Api.Entities;

namespace RentFlow.Api.Services;

public class OrganizationService : IOrganizationService
{
    private readonly AppDbContext _db;

    public OrganizationService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<Result<OrganizationResponseDto>> CreateAsync(string name, Guid userId)
    {
        var org = new Organization
        {
            Name = name,
            CreatedBy = userId
        };
        _db.Organizations.Add(org);
        await _db.SaveChangesAsync();

        var owner = new OrganizationMember
        {
            OrgId = org.Id,
            UserId = userId,
            Role = "owner",
            JoinedAt = DateTime.UtcNow
        };
        _db.OrganizationMembers.Add(owner);
        await _db.SaveChangesAsync();

        return Result<OrganizationResponseDto>.Created(new OrganizationResponseDto
        {
            Id = org.Id,
            Name = org.Name,
            CreatedAt = org.CreatedAt
        });
    }

    public async Task<PagedResult<OrganizationResponseDto>> ListAsync(
        Guid userId, int page, int pageSize, string? sortBy, string? sortDir)
    {
        var query = _db.OrganizationMembers
            .IgnoreQueryFilters()
            .Where(m => m.UserId == userId && m.DeletedAt == null)
            .Include(m => m.Organization)
            .Select(m => new OrganizationResponseDto
            {
                Id = m.Organization!.Id,
                Name = m.Organization.Name,
                CreatedAt = m.Organization.CreatedAt
            });

        return await query.ToPagedAsync(page, pageSize, sortBy, sortDir);
    }

    public async Task<Result<OrganizationResponseDto>> GetByIdAsync(Guid id)
    {
        var org = await _db.Organizations.FirstOrDefaultAsync(o => o.Id == id);
        if (org is null)
        {
            return Result<OrganizationResponseDto>.NotFound("NOT_FOUND", "Organization not found");
        }

        return Result<OrganizationResponseDto>.Ok(new OrganizationResponseDto
        {
            Id = org.Id,
            Name = org.Name,
            CreatedAt = org.CreatedAt
        });
    }
}
