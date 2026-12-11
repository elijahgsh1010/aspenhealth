using System.ComponentModel.DataAnnotations;

namespace Aspenhealth.Core.Utility.ExtraProperties;

public static class ObjectExtensionPropertyInfoExtensions
{
    public static ValidationAttribute[] GetValidationAttributes(this ObjectExtensionPropertyInfo propertyInfo)
    {
        return propertyInfo
            .Attributes
            .OfType<ValidationAttribute>()
            .ToArray();
    }
}

public class ObjectExtensionPropertyInfo 
{
    public ObjectExtensionInfo ObjectExtension { get; }

    public string Name { get; }

    public Type Type { get; }

    public List<Attribute> Attributes { get; }

    public List<Action<ObjectExtensionPropertyValidationContext>> Validators { get; }

    /// <summary>
    /// Indicates whether to check the other side of the object mapping
    /// if it explicitly defines the property. This property is used in;
    ///
    /// * .MapExtraPropertiesTo() extension method.
    /// * .MapExtraProperties() configuration for the AutoMapper.
    ///
    /// It this is true, these methods check if the mapping object
    /// has defined the property using the <see cref="ObjectExtensionManager"/>.
    ///
    /// Default: null (unspecified, uses the default logic).
    /// </summary>
    public bool? CheckPairDefinitionOnMapping { get; set; }

    public Dictionary<object, object> Configuration { get; }

    /// <summary>
    /// Uses as the default value if <see cref="DefaultValueFactory"/> was not set.
    /// </summary>
    public object DefaultValue { get; set; }

    /// <summary>
    /// Used with the first priority to create the default value for the property.
    /// Uses to the <see cref="DefaultValue"/> if this was not set.
    /// </summary>
    public Func<object> DefaultValueFactory { get; set; }

    public ExtensionPropertyLookupConfiguration Lookup { get; set; }

    public ObjectExtensionPropertyInfo(ObjectExtensionInfo objectExtension, Type type, string name)
    {
        ObjectExtension = objectExtension;
        Type = type;
        Name = name;

        Configuration = new Dictionary<object, object>();
        Attributes = new List<Attribute>();
        Validators = new List<Action<ObjectExtensionPropertyValidationContext>>();

        Attributes.AddRange(ExtensionPropertyHelper.GetDefaultAttributes(Type));
        DefaultValue = TypeHelper.GetDefaultValue(Type);
        Lookup = new ExtensionPropertyLookupConfiguration();
    }

    public object GetDefaultValue()
    {
        return ExtensionPropertyHelper.GetDefaultValue(Type, DefaultValueFactory, DefaultValue);
    }
}
