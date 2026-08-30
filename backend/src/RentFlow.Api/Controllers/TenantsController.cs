using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RentFlow.Api.Common;
using RentFlow.Api.DTOs;
using RentFlow.Api.Services;

namespace RentFlow.Api.Controllers;

[ApiController]
[Route("api/tenants")]
[Authorize]
public class TenantsController : ControllerBase
{
    private readonly ITenantService _tenantService;

    public TenantsController(ITenantService tenantService)
    {
        _tenantService = tenantService;
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateTenantDto dto)
    {
        var result = await _tenantService.CreateAsync(dto);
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
        [FromQuery] string? sortBy = "CreatedAt",
        [FromQuery] string? sortDir = "desc",
        [FromQuery] string? search = null)
    {
        var paged = await _tenantService.ListAsync(page, pageSize, sortBy, sortDir, search);
        return Ok(paged);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var result = await _tenantService.GetByIdAsync(id);
        return result.ToActionResult();
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, UpdateTenantDto dto)
    {
        var result = await _tenantService.UpdateAsync(id, dto);
        return result.ToActionResult();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var result = await _tenantService.DeleteAsync(id);
        if (!result.Succeeded)
        {
            return result.ToActionResult();
        }

        return NoContent();
    }
}