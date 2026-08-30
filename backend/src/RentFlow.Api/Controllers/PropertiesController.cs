using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RentFlow.Api.Common;
using RentFlow.Api.DTOs;
using RentFlow.Api.Services;

namespace RentFlow.Api.Controllers;

[ApiController]
[Route("api/properties")]
[Authorize]
public class PropertiesController : ControllerBase
{
    private readonly IPropertyService _propertyService;

    public PropertiesController(IPropertyService propertyService)
    {
        _propertyService = propertyService;
    }

    [HttpPost("portfolios/{portfolioId}")]
    public async Task<IActionResult> Create(Guid portfolioId, CreatePropertyDto dto)
    {
        var result = await _propertyService.CreateAsync(portfolioId, dto);
        if (!result.Succeeded)
        {
            return result.ToActionResult();
        }

        var response = result.Value!;
        return CreatedAtAction(nameof(GetById), new { id = response.Id }, new { data = response });
    }

    [HttpGet("portfolios/{portfolioId}")]
    public async Task<IActionResult> List(
        Guid portfolioId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] string? sortBy = "CreatedAt",
        [FromQuery] string? sortDir = "desc")
    {
        if (!await _propertyService.PortfolioExistsAsync(portfolioId))
        {
            return NotFound(new { error = new { code = "PORTFOLIO_NOT_FOUND", message = "Portfolio not found" } });
        }

        var paged = await _propertyService.ListAsync(portfolioId, page, pageSize, sortBy, sortDir);
        return Ok(paged);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var result = await _propertyService.GetByIdAsync(id);
        return result.ToActionResult();
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, UpdatePropertyDto dto)
    {
        var result = await _propertyService.UpdateAsync(id, dto);
        return result.ToActionResult();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var result = await _propertyService.DeleteAsync(id);
        if (!result.Succeeded)
        {
            return result.ToActionResult();
        }

        return NoContent();
    }
}