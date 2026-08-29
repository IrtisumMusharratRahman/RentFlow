using Microsoft.EntityFrameworkCore;
using RentFlow.Api.Common;
using RentFlow.Api.Entities;

namespace RentFlow.Api.Data;

public class AppDbContext : DbContext
{
    private readonly ICurrentContext? _currentContext;
    private readonly Guid _currentOrgId;

    public AppDbContext(DbContextOptions<AppDbContext> options, ICurrentContext? currentContext = null)
        : base(options)
    {
        _currentContext = currentContext;
        _currentOrgId = _currentContext?.OrgId ?? Guid.Empty;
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
                .GetMethod(nameof(ApplyAuditableFilter), System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static)!
                .MakeGenericMethod(entityType);
            apply.Invoke(null, new object[] { modelBuilder, _currentOrgId });
        }

        modelBuilder.Entity<User>()
            .HasQueryFilter(u => u.DeletedAt == null);
    }

    private static void ApplyAuditableFilter<T>(ModelBuilder modelBuilder, Guid currentOrgId) where T : AuditableEntity
    {
        modelBuilder.Entity<T>().HasQueryFilter(e => e.OrgId == currentOrgId && e.DeletedAt == null);
    }
}
