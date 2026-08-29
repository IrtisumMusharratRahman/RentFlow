using RentFlow.Api.Common;

namespace RentFlow.Api.Services;

public class CurrentContextService : ICurrentContext
{
    private readonly AsyncLocal<Guid?> _userId = new();
    private readonly AsyncLocal<Guid?> _orgId = new();
    private readonly AsyncLocal<string?> _role = new();

    public Guid? UserId => _userId.Value;
    public Guid? OrgId => _orgId.Value;
    public string? Role => _role.Value;

    public void SetUser(Guid userId) => _userId.Value = userId;

    public void SetOrg(Guid orgId, string role)
    {
        _orgId.Value = orgId;
        _role.Value = role;
    }

    public void Clear()
    {
        _userId.Value = null;
        _orgId.Value = null;
        _role.Value = null;
    }
}
