using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RentFlow.Api.Entities;

namespace RentFlow.Api.Data.Configurations;

public class PortfolioConfiguration : AuditableEntityConfiguration<Portfolio>
{
    public override void Configure(EntityTypeBuilder<Portfolio> builder)
    {
        base.Configure(builder);
        builder.Property(e => e.Name).HasMaxLength(200).IsRequired();
        builder.Property(e => e.Description).HasMaxLength(500).IsRequired(false);
        builder.HasOne<Organization>().WithMany(o => o.Portfolios).HasForeignKey(e => e.OrgId).OnDelete(DeleteBehavior.Cascade);
    }
}
