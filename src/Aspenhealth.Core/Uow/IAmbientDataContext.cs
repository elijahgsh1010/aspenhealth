using System.Collections.Concurrent;

namespace Aspenhealth.Core.Uow;

public interface IAmbientDataContext
{
    void SetData(string key, object? value);

    object? GetData(string key);
}

public class AsyncLocalAmbientDataContext : IAmbientDataContext
{
    private static readonly ConcurrentDictionary<string, AsyncLocal<object?>> AsyncLocalDictionary = new ConcurrentDictionary<string, AsyncLocal<object?>>();

    public void SetData(string key, object? value)
    {
        var asyncLocal = AsyncLocalDictionary.GetOrAdd(key, (k) => new AsyncLocal<object?>());
        asyncLocal.Value = value;
    }

    public object? GetData(string key)
    {
        var asyncLocal = AsyncLocalDictionary.GetOrAdd(key, (k) => new AsyncLocal<object?>());
        return asyncLocal.Value;
    }
}
