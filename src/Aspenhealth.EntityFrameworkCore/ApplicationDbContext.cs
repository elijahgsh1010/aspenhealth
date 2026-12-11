using Aspenhealth.Core.Repositories;
using Aspenhealth.Core.Utility;
using Aspenhealth.Domain;
using Aspenhealth.Domain.Billing;
using Aspenhealth.Domain.Conditions;
using Aspenhealth.Domain.Samples;
using Aspenhealth.Domain.Settings;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace Aspenhealth.EntityFrameworkCore;

public class ApplicationDbContext : IdentityDbContext<AppUser>, IEfCoreDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
        
    }
    
    public virtual DbSet<AppUser> AppUsers { get; set; }
    public virtual DbSet<Sample> Samples { get; set; }
    public virtual DbSet<Setting> Settings { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<AppUser>(b =>
        {
            b.ConfigureExtraProperties();
        });
        
        modelBuilder.Entity<Sample>(b =>
        {
        });
        
        modelBuilder.Entity<Setting>(b =>
        {
            b.HasIndex(x => new { x.Name, x.ProviderName, x.ProviderKey }).IsUnique();
        });
        
        modelBuilder.UseOpenIddict();
    }
    
    public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = new CancellationToken())
    {
        HandlePropertiesBeforeSave();
            
        return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
    }

    public async Task<int> SaveChangesOnDbContextAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
    {
        HandlePropertiesBeforeSave();
            
        return await base.SaveChangesAsync(cancellationToken);
    }
        
    protected virtual void HandlePropertiesBeforeSave()
    {
        foreach (var entry in ChangeTracker.Entries().ToList())
        {
            if (entry.State.IsIn(EntityState.Modified, EntityState.Deleted))
            {
                UpdateConcurrencyStamp(entry);
            }
        }
    }
        
    protected virtual void UpdateConcurrencyStamp(EntityEntry entry)
    {
        var entity = entry.Entity as IHasConcurrencyStamp;
        if (entity == null)
        {
            return;
        }

        Entry(entity).Property(x => x.ConcurrencyStamp).OriginalValue = entity.ConcurrencyStamp;
        entity.ConcurrencyStamp = Guid.NewGuid().ToString("N");
    }
}
