using Microsoft.EntityFrameworkCore;
using RentFlow.Api.Common;
using RentFlow.Api.Data;
using RentFlow.Api.DTOs;
using RentFlow.Api.Entities;

namespace RentFlow.Api.Services;

public class PropertyService : IPropertyService
{
    private readonly AppDbContext _db;

    public PropertyService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<bool> PortfolioExistsAsync(Guid portfolioId)
    {
        return await _db.Portfolios.AnyAsync(p => p.Id == portfolioId);
    }

    public async Task<Result<PropertyResponseDto>> CreateAsync(Guid portfolioId, CreatePropertyDto dto)
    {
        var portfolioExists = await _db.Portfolios.AnyAsync(p => p.Id == portfolioId);
        if (!portfolioExists)
        {
            return Result<PropertyResponseDto>.NotFound("PORTFOLIO_NOT_FOUND", "Portfolio not found");
        }

        var property = new Property
        {
            PortfolioId = portfolioId,
            Name = dto.Name,
            Address = dto.Address,
            Details = dto.Details
        };
        _db.Properties.Add(property);
        await _db.SaveChangesAsync();

        return Result<PropertyResponseDto>.Created(ToDto(property));
    }

    public async Task<PagedResult<PropertyResponseDto>> ListAsync(
        Guid portfolioId, int page, int pageSize, string? sortBy, string? sortDir)
    {
        var query = _db.Properties
            .Where(p => p.PortfolioId == portfolioId)
            .Select(p => ToDto(p));
        return await query.ToPagedAsync(page, pageSize, sortBy, sortDir);
    }

    public async Task<Result<PropertyResponseDto>> GetByIdAsync(Guid id)
    {
        var property = await _db.Properties.FirstOrDefaultAsync(p => p.Id == id);
        if (property is null)
        {
            return Result<PropertyResponseDto>.NotFound("NOT_FOUND", "Property not found");
        }

        return Result<PropertyResponseDto>.Ok(ToDto(property));
    }

    public async Task<Result<PropertyResponseDto>> UpdateAsync(Guid id, UpdatePropertyDto dto)
    {
        var property = await _db.Properties.FirstOrDefaultAsync(p => p.Id == id);
        if (property is null)
        {
            return Result<PropertyResponseDto>.NotFound("NOT_FOUND", "Property not found");
        }

        property.Name = dto.Name;
        property.Address = dto.Address;
        property.Details = dto.Details;
        await _db.SaveChangesAsync();

        return Result<PropertyResponseDto>.Ok(ToDto(property));
    }

    public async Task<Result<object>> DeleteAsync(Guid id)
    {
        var property = await _db.Properties.FirstOrDefaultAsync(p => p.Id == id);
        if (property is null)
        {
            return Result<object>.NotFound("NOT_FOUND", "Property not found");
        }

        var hasLeases = (await _db.Database
            .SqlQuery<int>($"SELECT COUNT(*) FROM leases WHERE property_id = {id} AND deleted_at IS NULL")
            .SingleAsync()) > 0;
        if (hasLeases)
        {
            return Result<object>.BadRequest("HAS_LEASES",
                "Cannot delete a property with active leases. Terminate or reassign its leases first");
        }

        property.DeletedAt = DateTime.UtcNow;
        _db.Properties.Update(property);
        await _db.SaveChangesAsync();

        return Result<object>.Ok(new object());
    }

    private static PropertyResponseDto ToDto(Property p) => new()
    {
        Id = p.Id,
        PortfolioId = p.PortfolioId,
        Name = p.Name,
        Address = p.Address,
        Details = p.Details,
        CreatedAt = p.CreatedAt
    };
}
