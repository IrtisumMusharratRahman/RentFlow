using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RentFlow.Api.Entities;

namespace RentFlow.Api.Data.Configurations;

public class OrganizationMemberConfiguration : AuditableEntityConfiguration<OrganizationMember>
{
    public override void Configure(EntityTypeBuilder<OrganizationMember> builder)
    {
        base.Configure(builder);
        builder.Property(e => e.UserId).IsRequired();
        builder.Property(e => e.Role).HasMaxLength(20).HasDefaultValue("manager").IsRequired();
        builder.Property(e => e.JoinedAt).HasDefaultValueSql("now()").IsRequired();
        builder.HasOne(e => e.Organization).WithMany(o => o.Members).HasForeignKey(e => e.OrgId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(e => e.User).WithMany(u => u.Memberships).HasForeignKey(e => e.UserId).OnDelete(DeleteBehavior.Cascade);
        builder.HasIndex(e => new { e.OrgId, e.UserId }).IsUnique().HasFilter("deleted_at IS NULL");
    }
}
