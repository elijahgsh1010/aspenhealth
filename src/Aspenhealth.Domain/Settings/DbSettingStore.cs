#nullable enable
using Aspenhealth.Core.Repositories;
using Aspenhealth.Core.Settings;
using Aspenhealth.Core.Uow;
using Aspenhealth.Core.Utility;
using Microsoft.EntityFrameworkCore;

namespace Aspenhealth.Domain.Settings;

/// <summary>
/// An <see cref="ISettingStore"/> that always reads the setting table, with no cache in between.
/// Use it (see <see cref="SettingServiceCollectionExtensions.AddDbSettingStore"/>) when a read must never be
/// stale, for example when something other than this app also writes the table.
/// </summary>
public class DbSettingStore : ISettingStore
{
    protected IRepository<Setting, Guid> SettingRepository { get; }
    protected IUnitOfWorkManager UnitOfWorkManager { get; }

    public DbSettingStore(IRepository<Setting, Guid> settingRepository, IUnitOfWorkManager unitOfWorkManager)
    {
        SettingRepository = settingRepository;
        UnitOfWorkManager = unitOfWorkManager;
    }

    public virtual async Task<string?> GetOrNullAsync(string name, string? providerName, string? providerKey)
    {
        using var uow = UnitOfWorkManager.Begin();

        var value = await (await SettingRepository.GetQueryableAsync())
            .Where(x => x.Name == name && x.ProviderName == providerName && x.ProviderKey == providerKey)
            .Select(x => x.Value)
            .FirstOrDefaultAsync();

        await uow.CompleteAsync();

        return value;
    }

    public virtual async Task<List<SettingValue>> GetAllAsync(string[] names, string? providerName, string? providerKey)
    {
        if (names.IsNullOrEmpty())
        {
            return new List<SettingValue>();
        }

        using var uow = UnitOfWorkManager.Begin();

        var values = await (await SettingRepository.GetQueryableAsync())
            .Where(x => names.Contains(x.Name) && x.ProviderName == providerName && x.ProviderKey == providerKey)
            .ToDictionaryAsync(x => x.Name, x => x.Value);

        await uow.CompleteAsync();

        return names.Select(name => new SettingValue(name, values.GetOrDefault(name))).ToList();
    }
}
