namespace RentFlow.Api.Entities;

public abstract class AuditableEntity : EntityBase, IHasCreatedBy
{
    public Guid OrgId { get; set; }
    public DateTime? DeletedAt { get; set; }
    public Guid? CreatedBy { get; set; }
}
