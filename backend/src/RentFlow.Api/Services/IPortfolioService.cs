using RentFlow.Api.Common;
using RentFlow.Api.DTOs;

namespace RentFlow.Api.Services;

public interface IPortfolioService
{
    Task<Result<PortfolioResponseDto>> CreateAsync(CreatePortfolioDto dto);
    Task<PagedResult<PortfolioResponseDto>> ListAsync(int page, int pageSize, string? sortBy, string? sortDir);
    Task<Result<PortfolioResponseDto>> GetByIdAsync(Guid id);
    Task<Result<PortfolioResponseDto>> UpdateAsync(Guid id, UpdatePortfolioDto dto);
    Task<Result<object>> DeleteAsync(Guid id);
}
