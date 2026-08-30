using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RentFlow.Api.Common;
using RentFlow.Api.DTOs;
using RentFlow.Api.Services;

namespace RentFlow.Api.Controllers;

[ApiController]
[Route("api/organizations/{orgId}/members")]
[Authorize]
public class OrganizationMembersController : ControllerBase
{
    private readonly IOrganizationMemberService _memberService;
    private readonly CurrentContextService _current;

    public OrganizationMembersController(IOrganizationMemberService memberService, CurrentContextService current)
    {
        _memberService = memberService;
        _current = current;
    }

    [HttpGet]
    public async Task<IActionResult> List(
        Guid orgId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] string? sortBy = null,
        [FromQuery] string? sortDir = "asc")
    {
        if (orgId != _current.OrgId)
        {
            return StatusCode(StatusCodes.Status403Forbidden,
                new { error = new { code = "FORBIDDEN", message = "Not a member of the specified org" } });
        }

        var paged = await _memberService.ListAsync(orgId, page, pageSize, sortBy, sortDir);
        return Ok(paged);
    }

    [HttpPost]
    public async Task<IActionResult> Add(Guid orgId, AddMemberDto dto)
    {
        if (_current.Role != "owner")
        {
            return StatusCode(StatusCodes.Status403Forbidden,
                new { error = new { code = "FORBIDDEN", message = "Only owners can manage members" } });
        }

        if (orgId != _current.OrgId)
        {
            return StatusCode(StatusCodes.Status403Forbidden,
                new { error = new { code = "FORBIDDEN", message = "Not a member of the specified org" } });
        }

        var result = await _memberService.AddAsync(orgId, dto);
        if (!result.Succeeded)
        {
            return result.ToActionResult();
        }

        var response = result.Value!;
        return Created($"/api/organizations/{orgId}/members/{response.UserId}", new { data = response });
    }

    [HttpDelete("{userId:guid}")]
    public async Task<IActionResult> Remove(Guid orgId, Guid userId)
    {
        if (_current.Role != "owner")
        {
            return StatusCode(StatusCodes.Status403Forbidden,
                new { error = new { code = "FORBIDDEN", message = "Only owners can manage members" } });
        }

        if (orgId != _current.OrgId)
        {
            return StatusCode(StatusCodes.Status403Forbidden,
                new { error = new { code = "FORBIDDEN", message = "Not a member of the specified org" } });
        }

        var result = await _memberService.RemoveAsync(orgId, userId, _current.UserId!.Value, _current.Role);
        if (!result.Succeeded)
        {
            return result.ToActionResult();
        }

        return NoContent();
    }
}
