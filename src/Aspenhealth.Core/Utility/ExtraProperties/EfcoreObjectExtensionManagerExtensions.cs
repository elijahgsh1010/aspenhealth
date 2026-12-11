using System.Diagnostics.CodeAnalysis;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Aspenhealth.Core.Utility.ExtraProperties;

public static class EfCoreObjectExtensionManagerExtensions
{
    public static ObjectExtensionManager MapEfCoreDbContext<TDbContext>(
        this ObjectExtensionManager objectExtensionManager,
        Action<ModelBuilder> modelBuilderAction)
        where TDbContext : DbContext
    {
        return objectExtensionManager.AddOrUpdate(
            typeof(TDbContext),
            options =>
            {
                options.MapEfCoreDbContext(modelBuilderAction);
            });
    }

    public static ObjectExtensionManager MapEfCoreEntity<TEntity>(
        this ObjectExtensionManager objectExtensionManager,
        Action<EntityTypeBuilder> entityTypeBuildAction)
    {
        return MapEfCoreEntity(
            objectExtensionManager,
            typeof(TEntity),
            entityTypeBuildAction);
    }

    public static ObjectExtensionManager MapEfCoreEntity(
        this ObjectExtensionManager objectExtensionManager,
        Type entityType,
        Action<EntityTypeBuilder> entityTypeBuildAction)
    {
        Check.NotNull(objectExtensionManager, nameof(objectExtensionManager));

        return objectExtensionManager.AddOrUpdate(
            entityType,
            options =>
            {
                options.MapEfCoreEntity(entityTypeBuildAction);
            });
    }

    public static ObjectExtensionManager MapEfCoreProperty<TEntity, TProperty>(
        this ObjectExtensionManager objectExtensionManager,
        string propertyName)
        where TEntity : IHasExtraProperties
    {
        return objectExtensionManager.MapEfCoreProperty(
            typeof(TEntity),
            typeof(TProperty),
            propertyName
        );
    }

    public static ObjectExtensionManager MapEfCoreProperty(
        [NotNull] this ObjectExtensionManager objectExtensionManager,
        [NotNull] Type entityType,
        [NotNull] Type propertyType,
        [NotNull] string propertyName)
    {
        Check.NotNull(objectExtensionManager, nameof(objectExtensionManager));

        return objectExtensionManager.AddOrUpdateProperty(
            entityType,
            propertyType,
            propertyName,
            options => { options.MapEfCore(); }
        );
    }

    [Obsolete("Use MapEfCoreProperty with EntityTypeAndPropertyBuildAction parameters.")]
    public static ObjectExtensionManager MapEfCoreProperty<TEntity, TProperty>(
        this ObjectExtensionManager objectExtensionManager,
        string propertyName,
        Action<PropertyBuilder>? propertyBuildAction)
        where TEntity : IHasExtraProperties
    {
        return objectExtensionManager.MapEfCoreProperty(
            typeof(TEntity),
            typeof(TProperty),
            propertyName,
            propertyBuildAction
        );
    }

    [Obsolete("Use MapEfCoreProperty with EntityTypeAndPropertyBuildAction parameters.")]
    public static ObjectExtensionManager MapEfCoreProperty(
        this ObjectExtensionManager objectExtensionManager,
        Type entityType,
        Type propertyType,
        string propertyName,
        Action<PropertyBuilder> propertyBuildAction)
    {
        Check.NotNull(objectExtensionManager, nameof(objectExtensionManager));

        return objectExtensionManager.AddOrUpdateProperty(
            entityType,
            propertyType,
            propertyName,
            options =>
            {
                options.MapEfCore(
                    propertyBuildAction
                );
            }
        );
    }

    public static ObjectExtensionManager MapEfCoreProperty<TEntity, TProperty>(
        this ObjectExtensionManager objectExtensionManager,
        string propertyName,
        Action<EntityTypeBuilder, PropertyBuilder> entityTypeAndPropertyBuildAction)
        where TEntity : IHasExtraProperties
    {
        return objectExtensionManager.MapEfCoreProperty(
            typeof(TEntity),
            typeof(TProperty),
            propertyName,
            entityTypeAndPropertyBuildAction
        );
    }

    public static ObjectExtensionManager MapEfCoreProperty(
        this ObjectExtensionManager objectExtensionManager,
        Type entityType,
        Type propertyType,
        string propertyName,
        Action<EntityTypeBuilder, PropertyBuilder> entityTypeAndPropertyBuildAction)
    {
        Check.NotNull(objectExtensionManager, nameof(objectExtensionManager));

        return objectExtensionManager.AddOrUpdateProperty(
            entityType,
            propertyType,
            propertyName,
            options =>
            {
                options.MapEfCore(
                    entityTypeAndPropertyBuildAction
                );
            }
        );
    }

    public static void ConfigureEfCoreEntity(
        [NotNull] this ObjectExtensionManager objectExtensionManager,
        [NotNull] EntityTypeBuilder typeBuilder)
    {
        Check.NotNull(objectExtensionManager, nameof(objectExtensionManager));
        Check.NotNull(typeBuilder, nameof(typeBuilder));

        var objectExtension = objectExtensionManager.GetOrNull(typeBuilder.Metadata.ClrType);
        if (objectExtension == null)
        {
            return;
        }

        var efCoreEntityMappings = objectExtension.GetEfCoreEntityMappings();

        foreach (var efCoreEntityMapping in efCoreEntityMappings)
        {
            efCoreEntityMapping.EntityTypeBuildAction?.Invoke(typeBuilder);
        }

        foreach (var property in objectExtension.GetProperties())
        {
            var efCoreMapping = property.GetEfCoreMappingOrNull();
            if (efCoreMapping == null)
            {
                continue;
            }

            /* Prevent multiple calls to the entityTypeBuilder.Property(...) method */
            if (typeBuilder.Metadata.FindProperty(property.Name) != null)
            {
                continue;
            }

            var propertyBuilder = typeBuilder.Property(property.Type, property.Name);

            efCoreMapping.EntityTypeAndPropertyBuildAction?.Invoke(typeBuilder, propertyBuilder);
#pragma warning disable 618
            efCoreMapping.PropertyBuildAction?.Invoke(propertyBuilder);
#pragma warning restore 618
        }
    }

    public static void ConfigureEfCoreDbContext<TDbContext>(
        [NotNull] this ObjectExtensionManager objectExtensionManager,
        [NotNull] ModelBuilder modelBuilder)
        where TDbContext : DbContext
    {
        Check.NotNull(objectExtensionManager, nameof(objectExtensionManager));
        Check.NotNull(modelBuilder, nameof(modelBuilder));

        var objectExtension = objectExtensionManager.GetOrNull(typeof(TDbContext));
        if (objectExtension == null)
        {
            return;
        }

        var efCoreDbContextMappings = objectExtension.GetEfCoreDbContextMappings();

        foreach (var efCoreDbContextMapping in efCoreDbContextMappings)
        {
            efCoreDbContextMapping.ModelBuildAction?.Invoke(modelBuilder);
        }
    }
}
