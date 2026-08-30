using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RentFlow.Api.Common;
using RentFlow.Api.DTOs;
using RentFlow.Api.Services;

namespace RentFlow.Api.Controllers;

[ApiController]
[Route("api/organizations")]
[Authorize]
public class OrganizationsController : ControllerBase
{
    private readonly IOrganizationService _orgService;
    private readonly CurrentContextService _current;

    public OrganizationsController(IOrganizationService orgService, CurrentContextService current)
    {
        _orgService = orgService;
        _current = current;
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateOrganizationDto dto)
    {
        var result = await _orgService.CreateAsync(dto.Name, _current.UserId!.Value);
        if (!result.Succeeded)
        {
            return result.ToActionResult();
        }

        var response = result.Value!;
        return CreatedAtAction(nameof(GetById), new { id = response.Id }, new { data = response });
    }

    [HttpGet]
    public async Task<IActionResult> List(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] string? sortBy = null,
        [FromQuery] string? sortDir = "asc")
    {
        var paged = await _orgService.ListAsync(_current.UserId!.Value, page, pageSize, sortBy, sortDir);
        return Ok(paged);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        if (id != _current.OrgId)
        {
            return StatusCode(StatusCodes.Status403Forbidden,
                new { error = new { code = "FORBIDDEN", message = "Not a member of the specified org" } });
        }

        var result = await _orgService.GetByIdAsync(id);
        return result.ToActionResult();
    }
}
