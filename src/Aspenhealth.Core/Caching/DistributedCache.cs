using Aspenhealth.Core.Uow;
using Aspenhealth.Core.Utility;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace Aspenhealth.Core.Caching;

/// <inheritdoc cref="IDistributedCache{TCacheItem}"/>
public class DistributedCache<TCacheItem> : DistributedCache<TCacheItem, string>, IDistributedCache<TCacheItem>
    where TCacheItem : class
{
    public DistributedCache(
        IOptions<AbpDistributedCacheOptions> distributedCacheOption,
        IDistributedCache cache,
        ICancellationTokenProvider cancellationTokenProvider,
        IDistributedCacheSerializer serializer,
        IDistributedCacheKeyNormalizer keyNormalizer,
        IUnitOfWorkManager unitOfWorkManager)
        : base(distributedCacheOption, cache, cancellationTokenProvider, serializer, keyNormalizer, unitOfWorkManager)
    {
    }
}

/// <inheritdoc cref="IDistributedCache{TCacheItem,TCacheKey}"/>
public class DistributedCache<TCacheItem, TCacheKey> : IDistributedCache<TCacheItem, TCacheKey>
    where TCacheItem : class
    where TCacheKey : notnull
{
    public const string UowCacheName = "AbpDistributedCache";

    public ILogger<DistributedCache<TCacheItem, TCacheKey>> Logger { get; set; }

    protected string CacheName { get; }

    protected IDistributedCache Cache { get; }

    protected ICancellationTokenProvider CancellationTokenProvider { get; }

    protected IDistributedCacheSerializer Serializer { get; }

    protected IDistributedCacheKeyNormalizer KeyNormalizer { get; }

    protected IUnitOfWorkManager UnitOfWorkManager { get; }

    protected SemaphoreSlim SyncSemaphore { get; } = new(1, 1);

    protected DistributedCacheEntryOptions DefaultCacheOptions { get; }

    private readonly AbpDistributedCacheOptions _distributedCacheOption;

    public DistributedCache(
        IOptions<AbpDistributedCacheOptions> distributedCacheOption,
        IDistributedCache cache,
        ICancellationTokenProvider cancellationTokenProvider,
        IDistributedCacheSerializer serializer,
        IDistributedCacheKeyNormalizer keyNormalizer,
        IUnitOfWorkManager unitOfWorkManager)
    {
        _distributedCacheOption = distributedCacheOption.Value;
        Cache = cache;
        CancellationTokenProvider = cancellationTokenProvider;
        Logger = NullLogger<DistributedCache<TCacheItem, TCacheKey>>.Instance;
        Serializer = serializer;
        KeyNormalizer = keyNormalizer;
        UnitOfWorkManager = unitOfWorkManager;

        CacheName = CacheNameAttribute.GetCacheName(typeof(TCacheItem));
        DefaultCacheOptions = GetDefaultCacheEntryOptions();
    }

    public virtual async Task<TCacheItem?> GetAsync(
        TCacheKey key,
        bool? hideErrors = null,
        bool considerUow = false,
        CancellationToken token = default)
    {
        hideErrors ??= _distributedCacheOption.HideErrors;

        if (ShouldConsiderUow(considerUow))
        {
            var pending = GetUnitOfWorkCache().GetOrDefault(key);
            if (pending != null)
            {
                if (pending.IsRemoved)
                {
                    return null;
                }

                if (pending.Value != null)
                {
                    return pending.Value;
                }
            }
        }

        byte[]? cachedBytes;

        try
        {
            cachedBytes = await Cache.GetAsync(NormalizeKey(key), CancellationTokenProvider.FallbackToProvider(token));
        }
        catch (Exception ex)
        {
            if (hideErrors == true)
            {
                HandleException(ex);
                return null;
            }

            throw;
        }

        return cachedBytes == null ? null : Serializer.Deserialize<TCacheItem>(cachedBytes);
    }

    public virtual async Task<KeyValuePair<TCacheKey, TCacheItem?>[]> GetManyAsync(
        IEnumerable<TCacheKey> keys,
        bool? hideErrors = null,
        bool considerUow = false,
        CancellationToken token = default)
    {
        hideErrors ??= _distributedCacheOption.HideErrors;

        var result = new List<KeyValuePair<TCacheKey, TCacheItem?>>();

        // One round trip per key: IDistributedCache has no multi-get.
        foreach (var key in keys)
        {
            result.Add(new KeyValuePair<TCacheKey, TCacheItem?>(
                key,
                await GetAsync(key, hideErrors, considerUow, token)));
        }

        return result.ToArray();
    }

    public virtual async Task<TCacheItem?> GetOrAddAsync(
        TCacheKey key,
        Func<Task<TCacheItem>> factory,
        Func<DistributedCacheEntryOptions>? optionsFactory = null,
        bool? hideErrors = null,
        bool considerUow = false,
        CancellationToken token = default)
    {
        var value = await GetAsync(key, hideErrors, considerUow, token);
        if (value != null)
        {
            return value;
        }

        await SyncSemaphore.WaitAsync(token);
        try
        {
            value = await GetAsync(key, hideErrors, considerUow, token);
            if (value != null)
            {
                return value;
            }

            value = await factory();

            await SetAsync(key, value, optionsFactory?.Invoke(), hideErrors, considerUow, token);
        }
        finally
        {
            SyncSemaphore.Release();
        }

        return value;
    }

    public virtual async Task SetAsync(
        TCacheKey key,
        TCacheItem value,
        DistributedCacheEntryOptions? options = null,
        bool? hideErrors = null,
        bool considerUow = false,
        CancellationToken token = default)
    {
        hideErrors ??= _distributedCacheOption.HideErrors;

        async Task SetRealCache()
        {
            try
            {
                await Cache.SetAsync(
                    NormalizeKey(key),
                    Serializer.Serialize(value),
                    options ?? DefaultCacheOptions,
                    CancellationTokenProvider.FallbackToProvider(token));
            }
            catch (Exception ex)
            {
                if (hideErrors == true)
                {
                    HandleException(ex);
                    return;
                }

                throw;
            }
        }

        if (ShouldConsiderUow(considerUow))
        {
            var uowCache = GetUnitOfWorkCache();
            if (uowCache.TryGetValue(key, out var existing))
            {
                existing.SetValue(value);
            }
            else
            {
                uowCache.Add(key, new UnitOfWorkCacheItem<TCacheItem>(value));
            }

            UnitOfWorkManager.Current?.OnCompleted(SetRealCache);
        }
        else
        {
            await SetRealCache();
        }
    }

    public virtual async Task SetManyAsync(
        IEnumerable<KeyValuePair<TCacheKey, TCacheItem>> items,
        DistributedCacheEntryOptions? options = null,
        bool? hideErrors = null,
        bool considerUow = false,
        CancellationToken token = default)
    {
        hideErrors ??= _distributedCacheOption.HideErrors;

        foreach (var item in items)
        {
            await SetAsync(item.Key, item.Value, options, hideErrors, considerUow, token);
        }
    }

    public virtual async Task RefreshAsync(
        TCacheKey key,
        bool? hideErrors = null,
        CancellationToken token = default)
    {
        hideErrors ??= _distributedCacheOption.HideErrors;

        try
        {
            await Cache.RefreshAsync(NormalizeKey(key), CancellationTokenProvider.FallbackToProvider(token));
        }
        catch (Exception ex)
        {
            if (hideErrors == true)
            {
                HandleException(ex);
                return;
            }

            throw;
        }
    }

    public virtual async Task RemoveAsync(
        TCacheKey key,
        bool? hideErrors = null,
        bool considerUow = false,
        CancellationToken token = default)
    {
        hideErrors ??= _distributedCacheOption.HideErrors;

        async Task RemoveRealCache()
        {
            try
            {
                await Cache.RemoveAsync(NormalizeKey(key), CancellationTokenProvider.FallbackToProvider(token));
            }
            catch (Exception ex)
            {
                if (hideErrors == true)
                {
                    HandleException(ex);
                    return;
                }

                throw;
            }
        }

        if (ShouldConsiderUow(considerUow))
        {
            var uowCache = GetUnitOfWorkCache();
            if (uowCache.TryGetValue(key, out var existing))
            {
                existing.RemoveValue();
            }
            else
            {
                uowCache.Add(key, new UnitOfWorkCacheItem<TCacheItem>().RemoveValue());
            }

            UnitOfWorkManager.Current?.OnCompleted(RemoveRealCache);
        }
        else
        {
            await RemoveRealCache();
        }
    }

    protected virtual string NormalizeKey(TCacheKey key)
    {
        return KeyNormalizer.NormalizeKey(new DistributedCacheKeyNormalizeArgs(key.ToString()!, CacheName));
    }

    protected virtual DistributedCacheEntryOptions GetDefaultCacheEntryOptions()
    {
        foreach (var configure in _distributedCacheOption.CacheConfigurators)
        {
            var options = configure.Invoke(CacheName);
            if (options != null)
            {
                return options;
            }
        }

        return _distributedCacheOption.GlobalCacheEntryOptions;
    }

    protected virtual void HandleException(Exception ex)
    {
        Logger.LogError(ex, "Distributed cache error for cache {CacheName}: {Message}", CacheName, ex.Message);
    }

    protected virtual bool ShouldConsiderUow(bool considerUow)
    {
        return considerUow && UnitOfWorkManager.Current != null;
    }

    protected virtual string GetUnitOfWorkCacheKey()
    {
        return UowCacheName + CacheName;
    }

    protected virtual Dictionary<TCacheKey, UnitOfWorkCacheItem<TCacheItem>> GetUnitOfWorkCache()
    {
        if (UnitOfWorkManager.Current == null)
        {
            throw new InvalidOperationException("There is no active unit of work.");
        }

        return UnitOfWorkManager.Current.GetOrAddItem(
            GetUnitOfWorkCacheKey(),
            _ => new Dictionary<TCacheKey, UnitOfWorkCacheItem<TCacheItem>>());
    }
}
