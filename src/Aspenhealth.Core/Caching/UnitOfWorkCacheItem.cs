namespace Aspenhealth.Core.Caching;

/// <summary>A cache change held back until the current unit of work completes.</summary>
public class UnitOfWorkCacheItem<TValue>
    where TValue : class
{
    public bool IsRemoved { get; set; }

    public TValue? Value { get; set; }

    public UnitOfWorkCacheItem()
    {
    }

    public UnitOfWorkCacheItem(TValue value)
    {
        Value = value;
    }

    public UnitOfWorkCacheItem<TValue> SetValue(TValue value)
    {
        Value = value;
        IsRemoved = false;
        return this;
    }

    public UnitOfWorkCacheItem<TValue> RemoveValue()
    {
        Value = null;
        IsRemoved = true;
        return this;
    }
}

public static class UnitOfWorkCacheItemExtensions
{
    public static TValue? GetUnRemovedValueOrNull<TValue>(this UnitOfWorkCacheItem<TValue>? item)
        where TValue : class
    {
        return item != null && !item.IsRemoved ? item.Value : null;
    }
}
