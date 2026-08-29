using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RentFlow.Api.Entities;

namespace RentFlow.Api.Data.Configurations;

public class PropertyConfiguration : AuditableEntityConfiguration<Property>
{
    public override void Configure(EntityTypeBuilder<Property> builder)
    {
        base.Configure(builder);
        builder.Property(e => e.Name).HasMaxLength(200).IsRequired();
        builder.Property(e => e.Address).HasMaxLength(500).IsRequired();
        builder.Property(e => e.Details).HasMaxLength(1000).IsRequired(false);
        builder.HasOne(e => e.Portfolio).WithMany(p => p.Properties).HasForeignKey(e => e.PortfolioId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(e => e.Organization).WithMany().HasForeignKey(e => e.OrgId).OnDelete(DeleteBehavior.Cascade);
    }
}
