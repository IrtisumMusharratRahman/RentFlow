using RentFlow.Api.Common;
using RentFlow.Api.DTOs;

namespace RentFlow.Api.Services;

public interface ITenantService
{
    Task<Result<TenantResponseDto>> CreateAsync(CreateTenantDto dto);
    Task<PagedResult<TenantResponseDto>> ListAsync(int page, int pageSize, string? sortBy, string? sortDir, string? search);
    Task<Result<TenantResponseDto>> GetByIdAsync(Guid id);
    Task<Result<TenantResponseDto>> UpdateAsync(Guid id, UpdateTenantDto dto);
    Task<Result<object>> DeleteAsync(Guid id);
}
