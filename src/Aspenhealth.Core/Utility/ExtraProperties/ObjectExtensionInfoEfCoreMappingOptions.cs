using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Aspenhealth.Core.Utility.ExtraProperties;

public class ObjectExtensionInfoEfCoreMappingOptions
{
    public ObjectExtensionInfo ObjectExtension { get; }

    public Action<EntityTypeBuilder> EntityTypeBuildAction { get; set; }

    public Action<ModelBuilder> ModelBuildAction { get; set; }

    public ObjectExtensionInfoEfCoreMappingOptions(
        ObjectExtensionInfo objectExtension,
        Action<EntityTypeBuilder> entityTypeBuildAction)
    {
        ObjectExtension = Check.NotNull(objectExtension, nameof(objectExtension));
        EntityTypeBuildAction = Check.NotNull(entityTypeBuildAction, nameof(entityTypeBuildAction));

        EntityTypeBuildAction = entityTypeBuildAction;
    }

    public ObjectExtensionInfoEfCoreMappingOptions(
        ObjectExtensionInfo objectExtension,
        Action<ModelBuilder> modelBuildAction)
    {
        ObjectExtension = Check.NotNull(objectExtension, nameof(objectExtension));
        ModelBuildAction = Check.NotNull(modelBuildAction, nameof(modelBuildAction));

        ModelBuildAction = modelBuildAction;
    }
}
