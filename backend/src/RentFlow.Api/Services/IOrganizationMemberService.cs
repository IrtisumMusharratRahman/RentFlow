using RentFlow.Api.Common;
using RentFlow.Api.DTOs;

namespace RentFlow.Api.Services;

public interface IOrganizationMemberService
{
    Task<PagedResult<MemberResponseDto>> ListAsync(Guid orgId, int page, int pageSize, string? sortBy, string? sortDir);
    Task<Result<MemberResponseDto>> AddAsync(Guid orgId, AddMemberDto dto);
    Task<Result<object>> RemoveAsync(Guid orgId, Guid userId, Guid currentUserId, string? currentRole);
}
