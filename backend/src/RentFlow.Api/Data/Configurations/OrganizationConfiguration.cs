using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RentFlow.Api.Entities;

namespace RentFlow.Api.Data.Configurations;

public class OrganizationConfiguration : EntityBaseConfiguration<Organization>
{
    public override void Configure(EntityTypeBuilder<Organization> builder)
    {
        base.Configure(builder);
        builder.Property(e => e.Name).HasMaxLength(200).IsRequired();
        builder.Property(e => e.CreatedBy).IsRequired(false);
    }
}
