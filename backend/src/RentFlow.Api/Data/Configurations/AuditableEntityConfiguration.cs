using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RentFlow.Api.Entities;

namespace RentFlow.Api.Data.Configurations;

public abstract class AuditableEntityConfiguration<T> : EntityBaseConfiguration<T> where T : AuditableEntity
{
    public override void Configure(EntityTypeBuilder<T> builder)
    {
        base.Configure(builder);
        builder.Property(e => e.OrgId).IsRequired();
        builder.Property(e => e.DeletedAt).IsRequired(false);
    }
}
