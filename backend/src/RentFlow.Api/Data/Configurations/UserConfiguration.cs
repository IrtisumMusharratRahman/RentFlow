using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RentFlow.Api.Entities;

namespace RentFlow.Api.Data.Configurations;

public class UserConfiguration : EntityBaseConfiguration<User>
{
    public override void Configure(EntityTypeBuilder<User> builder)
    {
        base.Configure(builder);
        builder.Property(e => e.Auth0Id).HasMaxLength(255).IsRequired();
        builder.HasIndex(e => e.Auth0Id).IsUnique();
        builder.Property(e => e.Email).HasMaxLength(255).IsRequired();
        builder.Property(e => e.DisplayName).HasMaxLength(200).IsRequired();
        builder.Property(e => e.DeletedAt).IsRequired(false);
    }
}
