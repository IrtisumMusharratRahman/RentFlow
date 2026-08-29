using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RentFlow.Api.Data;
using RentFlow.Api.DTOs;
using RentFlow.Api.Services;

namespace RentFlow.Api.Controllers;

[ApiController]
[Route("api/me")]
[Authorize]
public class MeController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly CurrentContextService _current;

    public MeController(AppDbContext db, CurrentContextService current)
    {
        _db = db;
        _current = current;
    }

    [HttpGet]
    public async Task<ActionResult<MeResponseDto>> Get()
    {
        var userId = _current.UserId;
        if (userId is null)
        {
            return Unauthorized();
        }

        var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == userId);
        if (user is null)
        {
            return Unauthorized();
        }

        var memberships = await _db.OrganizationMembers
            .Where(m => m.UserId == userId && m.DeletedAt == null)
            .Select(m => new OrgMembershipDto
            {
                OrgId = m.OrgId,
                Role = m.Role,
                Name = m.Organization != null ? m.Organization.Name : string.Empty
            })
            .ToListAsync();

        var response = new MeResponseDto
        {
            UserId = user.Id,
            Auth0Id = user.Auth0Id,
            Email = user.Email,
            DisplayName = user.DisplayName,
            Orgs = memberships
        };

        return Ok(new { data = response });
    }
}
