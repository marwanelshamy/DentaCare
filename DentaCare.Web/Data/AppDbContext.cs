using System.Reflection;
using DentaCare.Web.Models.Common;
using DentaCare.Web.Models.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace DentaCare.Web.Data;

public class AppDbContext : IdentityDbContext<ApplicationUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    // DbSet<T> properties are added here, one per entity, as we build each feature.

    public DbSet<Specialization> Specializations { get; set; } = null!;
    public DbSet<ServiceCategory> ServiceCategories { get; set; } = null!;
    public DbSet<DentalService> DentalServices { get; set; } = null!;
    public DbSet<Branch> Branches { get; set; } = null!;
    public DbSet<BranchWorkingHour> BranchWorkingHours { get; set; } = null!;
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder); // REQUIRED: creates the Identity tables

        // Picks up every IEntityTypeConfiguration<T> class in Data/Configurations automatically.
        builder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

        builder.Entity<ApplicationUser>(e =>
        {
            e.Property(u => u.FullName).HasMaxLength(150).IsRequired();
            e.Property(u => u.PreferredLanguage).HasMaxLength(5).IsRequired();
            e.Property(u => u.ProfileImagePath).HasMaxLength(300);
        });

        // Soft delete: every entity implementing ISoftDeletable automatically hides deleted rows.
        foreach (var entityType in builder.Model.GetEntityTypes())
        {
            if (typeof(ISoftDeletable).IsAssignableFrom(entityType.ClrType))
            {
                typeof(AppDbContext)
                    .GetMethod(nameof(ApplySoftDeleteFilter), BindingFlags.NonPublic | BindingFlags.Static)!
                    .MakeGenericMethod(entityType.ClrType)
                    .Invoke(null, new object[] { builder });
            }
        }
    }

    private static void ApplySoftDeleteFilter<T>(ModelBuilder builder) where T : class, ISoftDeletable
    {
        builder.Entity<T>().HasQueryFilter(e => !e.IsDeleted);
    }

    public override int SaveChanges()
    {
        ApplyAutomaticFields();
        return base.SaveChanges();
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        ApplyAutomaticFields();
        return base.SaveChangesAsync(cancellationToken);
    }

    /// <summary>Runs before every save: sets timestamps and turns deletes into soft deletes.</summary>
    private void ApplyAutomaticFields()
    {
        var now = DateTime.UtcNow;

        foreach (var entry in ChangeTracker.Entries().ToList())
        {
            if (entry.Entity is BaseEntity baseEntity)
            {
                if (entry.State == EntityState.Added) baseEntity.CreatedAtUtc = now;
                else if (entry.State == EntityState.Modified) baseEntity.UpdatedAtUtc = now;
            }

            if (entry.Entity is ISoftDeletable soft && entry.State == EntityState.Deleted)
            {
                entry.State = EntityState.Modified; // do not really delete
                soft.IsDeleted = true;
                soft.DeletedAtUtc = now;
            }
        }
    }
}