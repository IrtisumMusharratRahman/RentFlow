using Microsoft.EntityFrameworkCore;
using RentFlow.Api.Common;
using RentFlow.Api.Data;
using RentFlow.Api.DTOs;
using RentFlow.Api.Entities;

namespace RentFlow.Api.Services;

public class OrganizationMemberService : IOrganizationMemberService
{
    private readonly AppDbContext _db;

    public OrganizationMemberService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<PagedResult<MemberResponseDto>> ListAsync(
        Guid orgId, int page, int pageSize, string? sortBy, string? sortDir)
    {
        var query = _db.OrganizationMembers
            .Where(m => m.OrgId == orgId && m.DeletedAt == null)
            .Include(m => m.User)
            .Select(m => new MemberResponseDto
            {
                UserId = m.UserId,
                Email = m.User != null ? m.User.Email : string.Empty,
                DisplayName = m.User != null ? m.User.DisplayName : string.Empty,
                Role = m.Role,
                JoinedAt = m.JoinedAt
            });

        return await query.ToPagedAsync(page, pageSize, sortBy, sortDir);
    }

    public async Task<Result<MemberResponseDto>> AddAsync(Guid orgId, AddMemberDto dto)
    {
        if (!dto.UserId.HasValue
            && string.IsNullOrWhiteSpace(dto.Email)
            && string.IsNullOrWhiteSpace(dto.Auth0Id))
        {
            return Result<MemberResponseDto>.BadRequest("INVALID_REQUEST", "Provide userId, email, or auth0Id");
        }

        User? user = null;
        if (dto.UserId.HasValue)
        {
            user = await _db.Users.FirstOrDefaultAsync(u => u.Id == dto.UserId.Value && u.DeletedAt == null);
        }
        else if (!string.IsNullOrWhiteSpace(dto.Email))
        {
            user = await _db.Users.FirstOrDefaultAsync(u => u.Email == dto.Email && u.DeletedAt == null);
        }
        else if (!string.IsNullOrWhiteSpace(dto.Auth0Id))
        {
            user = await _db.Users.FirstOrDefaultAsync(u => u.Auth0Id == dto.Auth0Id && u.DeletedAt == null);
        }

        if (user is null)
        {
            return Result<MemberResponseDto>.NotFound("USER_NOT_FOUND", "User must log in first");
        }

        var existing = await _db.OrganizationMembers
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(m => m.OrgId == orgId && m.UserId == user.Id && m.DeletedAt == null);
        if (existing is not null)
        {
            return Result<MemberResponseDto>.Conflict("ALREADY_MEMBER", "User is already a member of this org");
        }

        var member = new OrganizationMember
        {
            OrgId = orgId,
            UserId = user.Id,
            Role = "manager",
            JoinedAt = DateTime.UtcNow
        };
        _db.OrganizationMembers.Add(member);
        await _db.SaveChangesAsync();

        return Result<MemberResponseDto>.Created(new MemberResponseDto
        {
            UserId = user.Id,
            Email = user.Email,
            DisplayName = user.DisplayName,
            Role = member.Role,
            JoinedAt = member.JoinedAt
        });
    }

    public async Task<Result<object>> RemoveAsync(Guid orgId, Guid userId, Guid currentUserId, string? currentRole)
    {
        if (userId == currentUserId
            && string.Equals(currentRole, "owner", StringComparison.OrdinalIgnoreCase))
        {
            var otherOwners = await _db.OrganizationMembers
                .IgnoreQueryFilters()
                .CountAsync(m => m.OrgId == orgId && m.Role == "owner"
                               && m.DeletedAt == null && m.UserId != userId);
            if (otherOwners == 0)
            {
                return Result<object>.BadRequest("LAST_OWNER", "Cannot remove the only owner");
            }
        }

        var member = await _db.OrganizationMembers
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(m => m.OrgId == orgId && m.UserId == userId && m.DeletedAt == null);
        if (member is null)
        {
            return Result<object>.NotFound("NOT_FOUND", "Membership not found");
        }

        member.DeletedAt = DateTime.UtcNow;
        _db.OrganizationMembers.Update(member);
        await _db.SaveChangesAsync();

        return Result<object>.Ok(new object());
    }
}
