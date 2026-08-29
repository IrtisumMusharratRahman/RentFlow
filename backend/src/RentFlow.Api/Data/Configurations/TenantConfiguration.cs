using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RentFlow.Api.Entities;

namespace RentFlow.Api.Data.Configurations;

public class TenantConfiguration : AuditableEntityConfiguration<Tenant>
{
    public override void Configure(EntityTypeBuilder<Tenant> builder)
    {
        base.Configure(builder);
        builder.Property(e => e.Name).HasMaxLength(200).IsRequired();
        builder.Property(e => e.Phone).HasMaxLength(20).IsRequired();
        builder.Property(e => e.Email).HasMaxLength(255).IsRequired(false);
        builder.Property(e => e.Nid).HasMaxLength(50).IsRequired(false);
        builder.Property(e => e.Address).HasMaxLength(500).IsRequired(false);
        builder.HasOne(e => e.Organization).WithMany().HasForeignKey(e => e.OrgId).OnDelete(DeleteBehavior.Cascade);
    }
}
