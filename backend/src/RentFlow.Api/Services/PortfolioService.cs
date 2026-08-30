using Microsoft.EntityFrameworkCore;
using RentFlow.Api.Common;
using RentFlow.Api.Data;
using RentFlow.Api.DTOs;
using RentFlow.Api.Entities;

namespace RentFlow.Api.Services;

public class PortfolioService : IPortfolioService
{
    private readonly AppDbContext _db;

    public PortfolioService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<Result<PortfolioResponseDto>> CreateAsync(CreatePortfolioDto dto)
    {
        var portfolio = new Portfolio
        {
            Name = dto.Name,
            Description = dto.Description
        };
        _db.Portfolios.Add(portfolio);
        await _db.SaveChangesAsync();

        return Result<PortfolioResponseDto>.Created(ToDto(portfolio));
    }

    public async Task<PagedResult<PortfolioResponseDto>> ListAsync(
        int page, int pageSize, string? sortBy, string? sortDir)
    {
        var query = _db.Portfolios.Select(p => ToDto(p));
        return await query.ToPagedAsync(page, pageSize, sortBy, sortDir);
    }

    public async Task<Result<PortfolioResponseDto>> GetByIdAsync(Guid id)
    {
        var portfolio = await _db.Portfolios.FirstOrDefaultAsync(p => p.Id == id);
        if (portfolio is null)
        {
            return Result<PortfolioResponseDto>.NotFound("NOT_FOUND", "Portfolio not found");
        }

        return Result<PortfolioResponseDto>.Ok(ToDto(portfolio));
    }

    public async Task<Result<PortfolioResponseDto>> UpdateAsync(Guid id, UpdatePortfolioDto dto)
    {
        var portfolio = await _db.Portfolios.FirstOrDefaultAsync(p => p.Id == id);
        if (portfolio is null)
        {
            return Result<PortfolioResponseDto>.NotFound("NOT_FOUND", "Portfolio not found");
        }

        portfolio.Name = dto.Name;
        portfolio.Description = dto.Description;
        await _db.SaveChangesAsync();

        return Result<PortfolioResponseDto>.Ok(ToDto(portfolio));
    }

    public async Task<Result<object>> DeleteAsync(Guid id)
    {
        var portfolio = await _db.Portfolios.FirstOrDefaultAsync(p => p.Id == id);
        if (portfolio is null)
        {
            return Result<object>.NotFound("NOT_FOUND", "Portfolio not found");
        }

        var hasProperties = await _db.Properties.AnyAsync(p => p.PortfolioId == id);
        if (hasProperties)
        {
            return Result<object>.BadRequest("PORTFOLIO_HAS_PROPERTIES",
                "Delete or reassign all properties in this portfolio first");
        }

        portfolio.DeletedAt = DateTime.UtcNow;
        _db.Portfolios.Update(portfolio);
        await _db.SaveChangesAsync();

        return Result<object>.Ok(new object());
    }

    private static PortfolioResponseDto ToDto(Portfolio p) => new()
    {
        Id = p.Id,
        Name = p.Name,
        Description = p.Description,
        CreatedAt = p.CreatedAt
    };
}
