namespace RentFlow.Api.Entities;

public interface IHasCreatedBy
{
    Guid? CreatedBy { get; set; }
}
