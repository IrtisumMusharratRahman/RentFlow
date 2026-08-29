namespace RentFlow.Api.Common;

public interface ICurrentContext
{
    Guid? UserId { get; }
    Guid? OrgId { get; }
    string? Role { get; }
}
