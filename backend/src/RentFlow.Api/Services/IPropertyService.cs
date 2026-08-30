using RentFlow.Api.Common;
using RentFlow.Api.DTOs;

namespace RentFlow.Api.Services;

public interface IPropertyService
{
    Task<Result<PropertyResponseDto>> CreateAsync(Guid portfolioId, CreatePropertyDto dto);
    Task<bool> PortfolioExistsAsync(Guid portfolioId);
    Task<PagedResult<PropertyResponseDto>> ListAsync(Guid portfolioId, int page, int pageSize, string? sortBy, string? sortDir);
    Task<Result<PropertyResponseDto>> GetByIdAsync(Guid id);
    Task<Result<PropertyResponseDto>> UpdateAsync(Guid id, UpdatePropertyDto dto);
    Task<Result<object>> DeleteAsync(Guid id);
}
