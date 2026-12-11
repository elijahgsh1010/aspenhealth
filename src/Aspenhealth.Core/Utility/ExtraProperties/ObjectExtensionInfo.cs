using System.Collections.Concurrent;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;

namespace Aspenhealth.Core.Utility.ExtraProperties;

public class ObjectExtensionInfo
{
    public Type Type { get; }

    protected ConcurrentDictionary<string, ObjectExtensionPropertyInfo> Properties { get; }

    public ConcurrentDictionary<object, object> Configuration { get; }

    public List<Action<ObjectExtensionValidationContext>> Validators { get; }

    public ObjectExtensionInfo([NotNull] Type type)
    {
        Type = type;
        Properties = new ConcurrentDictionary<string, ObjectExtensionPropertyInfo>();
        Configuration = new ConcurrentDictionary<object, object>();
        Validators = new List<Action<ObjectExtensionValidationContext>>();
    }

    public virtual bool HasProperty(string propertyName)
    {
        return Properties.ContainsKey(propertyName);
    }

    public virtual ObjectExtensionInfo AddOrUpdateProperty<TProperty>(string propertyName, Action<ObjectExtensionPropertyInfo> configureAction = null)
    {
        return AddOrUpdateProperty(
            typeof(TProperty),
            propertyName,
            configureAction
        );
    }

    public virtual ObjectExtensionInfo AddOrUpdateProperty(Type propertyType, string propertyName, Action<ObjectExtensionPropertyInfo> configureAction = null)
    {
        var propertyInfo = Properties.GetOrAdd(
            propertyName,
            _ => new ObjectExtensionPropertyInfo(this, propertyType, propertyName)
        );

        configureAction?.Invoke(propertyInfo);

        return this;
    }

    public virtual ImmutableList<ObjectExtensionPropertyInfo> GetProperties()
    {
        return Properties.OrderBy(t => t.Key)
                        .Select(t => t.Value)
                        .ToImmutableList();
    }

    public virtual ObjectExtensionPropertyInfo GetPropertyOrNull(
        [NotNull] string propertyName)
    {
        return Properties.GetOrDefault(propertyName);
    }
}