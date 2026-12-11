using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Aspenhealth.Core.Utility.ExtraProperties;

public class ObjectExtensionPropertyInfoEfCoreMappingOptions
{
    public ObjectExtensionPropertyInfo ExtensionProperty { get; }

    public ObjectExtensionInfo ObjectExtension => ExtensionProperty.ObjectExtension;

    [Obsolete("Use EntityTypeAndPropertyBuildAction property.")]
    public Action<PropertyBuilder> PropertyBuildAction { get; set; }

    public Action<EntityTypeBuilder, PropertyBuilder> EntityTypeAndPropertyBuildAction { get; set; }

    [Obsolete("Use other constructors.")]
    public ObjectExtensionPropertyInfoEfCoreMappingOptions(
        ObjectExtensionPropertyInfo extensionProperty,
        Action<PropertyBuilder> propertyBuildAction = null,
        Action<EntityTypeBuilder, PropertyBuilder> entityTypeAndPropertyBuildAction = null)
    {
        ExtensionProperty = Check.NotNull(extensionProperty, nameof(extensionProperty));

        PropertyBuildAction = propertyBuildAction;
        EntityTypeAndPropertyBuildAction = entityTypeAndPropertyBuildAction;
    }

    public ObjectExtensionPropertyInfoEfCoreMappingOptions(
        ObjectExtensionPropertyInfo extensionProperty)
    {
        ExtensionProperty = Check.NotNull(extensionProperty, nameof(extensionProperty));
    }

    public ObjectExtensionPropertyInfoEfCoreMappingOptions(
        ObjectExtensionPropertyInfo extensionProperty,
        Action<EntityTypeBuilder, PropertyBuilder> entityTypeAndPropertyBuildAction)
    {
        ExtensionProperty = Check.NotNull(extensionProperty, nameof(extensionProperty));

        EntityTypeAndPropertyBuildAction = entityTypeAndPropertyBuildAction;
    }
}
