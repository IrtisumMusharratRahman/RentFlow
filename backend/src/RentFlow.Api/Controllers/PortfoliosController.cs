using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RentFlow.Api.Common;
using RentFlow.Api.DTOs;
using RentFlow.Api.Services;

namespace RentFlow.Api.Controllers;

[ApiController]
[Route("api/portfolios")]
[Authorize]
public class PortfoliosController : ControllerBase
{
    private readonly IPortfolioService _portfolioService;

    public PortfoliosController(IPortfolioService portfolioService)
    {
        _portfolioService = portfolioService;
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreatePortfolioDto dto)
    {
        var result = await _portfolioService.CreateAsync(dto);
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
        [FromQuery] string? sortDir = "desc")
    {
        var paged = await _portfolioService.ListAsync(page, pageSize, sortBy, sortDir);
        return Ok(paged);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var result = await _portfolioService.GetByIdAsync(id);
        return result.ToActionResult();
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, UpdatePortfolioDto dto)
    {
        var result = await _portfolioService.UpdateAsync(id, dto);
        return result.ToActionResult();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var result = await _portfolioService.DeleteAsync(id);
        if (!result.Succeeded)
        {
            return result.ToActionResult();
        }

        return NoContent();
    }
}
