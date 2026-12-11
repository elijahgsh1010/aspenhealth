#nullable enable
using Aspenhealth.Core;
using Aspenhealth.Core.Caching;
using Aspenhealth.Core.Repositories;
using Aspenhealth.Core.Settings;
using Aspenhealth.Core.Uow;
using Aspenhealth.Core.Utility;
using Microsoft.EntityFrameworkCore;

namespace Aspenhealth.Domain.Settings;

public class SettingManagementStore : ISettingManagementStore
{
    protected IDistributedCache<SettingCacheItem> Cache { get; }
    protected ISettingDefinitionManager SettingDefinitionManager { get; }
    protected IRepository<Setting, Guid> SettingRepository { get; }
    protected IUnitOfWorkManager UnitOfWorkManager { get; }

    public SettingManagementStore(
        IRepository<Setting, Guid> settingRepository,
        IDistributedCache<SettingCacheItem> cache,
        ISettingDefinitionManager settingDefinitionManager,
        IUnitOfWorkManager unitOfWorkManager)
    {
        SettingRepository = settingRepository;
        Cache = cache;
        SettingDefinitionManager = settingDefinitionManager;
        UnitOfWorkManager = unitOfWorkManager;
    }

    public virtual async Task<string?> GetOrNullAsync(string name, string? providerName, string? providerKey)
    {
        return (await GetCacheItemAsync(name, providerName, providerKey)).Value;
    }

    public virtual async Task<List<SettingValue>> GetListAsync(string? providerName, string? providerKey)
    {
        using var uow = UnitOfWorkManager.Begin();

        var settings = await (await SettingRepository.GetQueryableAsync())
            .Where(x => x.ProviderName == providerName && x.ProviderKey == providerKey)
            .ToListAsync();

        await uow.CompleteAsync();

        return settings.Select(s => new SettingValue(s.Name, s.Value)).ToList();
    }

    public virtual async Task<List<SettingValue>> GetListAsync(string[] names, string? providerName, string? providerKey)
    {
        Check.NotNull(names, nameof(names));

        var result = new List<SettingValue>();
        foreach (var name in names)
        {
            result.Add(new SettingValue(name, (await GetCacheItemAsync(name, providerName, providerKey)).Value));
        }

        return result;
    }

    public virtual async Task SetAsync(string name, string value, string? providerName, string? providerKey)
    {
        using var uow = UnitOfWorkManager.Begin();

        var setting = await FindAsync(name, providerName, providerKey);
        if (setting == null)
        {
            await SettingRepository.InsertAsync(new Setting(Guid.NewGuid(), name, value, providerName, providerKey));
        }
        else
        {
            setting.Value = value;
            await SettingRepository.UpdateAsync(setting);
        }

        await Cache.SetAsync(
            SettingCacheItem.CalculateCacheKey(name, providerName, providerKey),
            new SettingCacheItem(value),
            considerUow: true);

        await uow.CompleteAsync();
    }

    public virtual async Task DeleteAsync(string name, string? providerName, string? providerKey)
    {
        using var uow = UnitOfWorkManager.Begin();

        var setting = await FindAsync(name, providerName, providerKey);
        if (setting != null)
        {
            await SettingRepository.DeleteAsync(setting);

            await Cache.RemoveAsync(
                SettingCacheItem.CalculateCacheKey(name, providerName, providerKey),
                considerUow: true);
        }

        await uow.CompleteAsync();
    }

    protected virtual async Task<SettingCacheItem> GetCacheItemAsync(string name, string? providerName, string? providerKey)
    {
        var cacheKey = SettingCacheItem.CalculateCacheKey(name, providerName, providerKey);
        var cacheItem = await Cache.GetAsync(cacheKey, considerUow: true);
        if (cacheItem != null)
        {
            return cacheItem;
        }

        cacheItem = new SettingCacheItem(null);

        await LoadCacheItemsAsync(providerName, providerKey, name, cacheItem);

        return cacheItem;
    }

    protected virtual async Task LoadCacheItemsAsync(
        string? providerName,
        string? providerKey,
        string currentName,
        SettingCacheItem currentCacheItem)
    {
        var settingDefinitions = await SettingDefinitionManager.GetAllAsync();

        using var uow = UnitOfWorkManager.Begin();

        var savedValues = await (await SettingRepository.GetQueryableAsync())
            .Where(x => x.ProviderName == providerName && x.ProviderKey == providerKey)
            .ToDictionaryAsync(x => x.Name, x => x.Value);

        await uow.CompleteAsync();

        var cacheItems = new List<KeyValuePair<string, SettingCacheItem>>();

        foreach (var settingDefinition in settingDefinitions)
        {
            var value = savedValues.GetOrDefault(settingDefinition.Name);

            cacheItems.Add(new KeyValuePair<string, SettingCacheItem>(
                SettingCacheItem.CalculateCacheKey(settingDefinition.Name, providerName, providerKey),
                new SettingCacheItem(value)));

            if (settingDefinition.Name == currentName)
            {
                currentCacheItem.Value = value;
            }
        }

        await Cache.SetManyAsync(cacheItems, considerUow: false);
    }

    protected virtual async Task<Setting?> FindAsync(string name, string? providerName, string? providerKey)
    {
        return await (await SettingRepository.GetQueryableAsync())
            .FirstOrDefaultAsync(x => x.Name == name && x.ProviderName == providerName && x.ProviderKey == providerKey);
    }
}
