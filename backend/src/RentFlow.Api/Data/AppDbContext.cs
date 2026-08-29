using System.Reflection;
using Microsoft.EntityFrameworkCore;
using RentFlow.Api.Common;
using RentFlow.Api.Entities;

namespace RentFlow.Api.Data;

public class AppDbContext : DbContext
{
    private readonly ICurrentContext? _currentContext;

    public AppDbContext(DbContextOptions<AppDbContext> options, ICurrentContext? currentContext = null)
        : base(options)
    {
        _currentContext = currentContext;
    }

    public DbSet<Organization> Organizations => Set<Organization>();
    public DbSet<User> Users => Set<User>();
    public DbSet<OrganizationMember> OrganizationMembers => Set<OrganizationMember>();
    public DbSet<Portfolio> Portfolios => Set<Portfolio>();
    public DbSet<Property> Properties => Set<Property>();
    public DbSet<Tenant> Tenants => Set<Tenant>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

        foreach (var entityType in modelBuilder.Model.GetEntityTypes()
                     .Where(t => typeof(AuditableEntity).IsAssignableFrom(t.ClrType) && !t.ClrType.IsAbstract)
                     .Select(t => t.ClrType))
        {
            var apply = typeof(AppDbContext)
                .GetMethod(nameof(ApplyAuditableFilter), BindingFlags.NonPublic | BindingFlags.Instance)!
                .MakeGenericMethod(entityType);
            apply.Invoke(this, new object[] { modelBuilder });
        }

        modelBuilder.Entity<User>()
            .HasQueryFilter(u => u.DeletedAt == null);
    }

    private void ApplyAuditableFilter<T>(ModelBuilder modelBuilder) where T : AuditableEntity
    {
        modelBuilder.Entity<T>()
            .HasQueryFilter(e => e.OrgId == (_currentContext == null ? Guid.Empty : _currentContext.OrgId)
                                 && e.DeletedAt == null);
    }
}
