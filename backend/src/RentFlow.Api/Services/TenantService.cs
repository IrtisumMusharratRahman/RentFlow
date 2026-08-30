using Microsoft.EntityFrameworkCore;
using RentFlow.Api.Common;
using RentFlow.Api.Data;
using RentFlow.Api.DTOs;
using RentFlow.Api.Entities;

namespace RentFlow.Api.Services;

public class TenantService : ITenantService
{
    private readonly AppDbContext _db;

    public TenantService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<Result<TenantResponseDto>> CreateAsync(CreateTenantDto dto)
    {
        var tenant = new Tenant
        {
            Name = dto.Name,
            Phone = dto.Phone,
            Email = dto.Email,
            Nid = dto.Nid,
            Address = dto.Address
        };
        _db.Tenants.Add(tenant);
        await _db.SaveChangesAsync();

        return Result<TenantResponseDto>.Created(ToDto(tenant));
    }

    public async Task<PagedResult<TenantResponseDto>> ListAsync(
        int page, int pageSize, string? sortBy, string? sortDir, string? search)
    {
        var query = _db.Tenants.AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.ToLower();
            query = query.Where(t => t.Name.ToLower().Contains(term) || t.Phone.Contains(search));
        }

        var projected = query.Select(t => ToDto(t));
        return await projected.ToPagedAsync(page, pageSize, sortBy, sortDir);
    }

    public async Task<Result<TenantResponseDto>> GetByIdAsync(Guid id)
    {
        var tenant = await _db.Tenants.FirstOrDefaultAsync(t => t.Id == id);
        if (tenant is null)
        {
            return Result<TenantResponseDto>.NotFound("NOT_FOUND", "Tenant not found");
        }

        return Result<TenantResponseDto>.Ok(ToDto(tenant));
    }

    public async Task<Result<TenantResponseDto>> UpdateAsync(Guid id, UpdateTenantDto dto)
    {
        var tenant = await _db.Tenants.FirstOrDefaultAsync(t => t.Id == id);
        if (tenant is null)
        {
            return Result<TenantResponseDto>.NotFound("NOT_FOUND", "Tenant not found");
        }

        tenant.Name = dto.Name;
        tenant.Phone = dto.Phone;
        tenant.Email = dto.Email;
        tenant.Nid = dto.Nid;
        tenant.Address = dto.Address;
        await _db.SaveChangesAsync();

        return Result<TenantResponseDto>.Ok(ToDto(tenant));
    }

    public async Task<Result<object>> DeleteAsync(Guid id)
    {
        var tenant = await _db.Tenants.FirstOrDefaultAsync(t => t.Id == id);
        if (tenant is null)
        {
            return Result<object>.NotFound("NOT_FOUND", "Tenant not found");
        }

        var hasLeases = (await _db.Database
            .SqlQuery<int>($"SELECT COUNT(*) FROM leases WHERE tenant_id = {id} AND deleted_at IS NULL")
            .SingleAsync()) > 0;
        if (hasLeases)
        {
            return Result<object>.BadRequest("HAS_LEASES",
                "Cannot delete a tenant with active leases. Terminate or reassign its leases first");
        }

        tenant.DeletedAt = DateTime.UtcNow;
        _db.Tenants.Update(tenant);
        await _db.SaveChangesAsync();

        return Result<object>.Ok(new object());
    }

    private static TenantResponseDto ToDto(Tenant t) => new()
    {
        Id = t.Id,
        Name = t.Name,
        Phone = t.Phone,
        Email = t.Email,
        Nid = t.Nid,
        Address = t.Address,
        CreatedAt = t.CreatedAt
    };
}
