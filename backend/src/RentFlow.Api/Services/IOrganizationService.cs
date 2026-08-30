using RentFlow.Api.Common;
using RentFlow.Api.DTOs;

namespace RentFlow.Api.Services;

public interface IOrganizationService
{
    Task<Result<OrganizationResponseDto>> CreateAsync(string name, Guid userId);
    Task<PagedResult<OrganizationResponseDto>> ListAsync(Guid userId, int page, int pageSize, string? sortBy, string? sortDir);
    Task<Result<OrganizationResponseDto>> GetByIdAsync(Guid id);
}
