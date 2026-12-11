#nullable enable
using System.ComponentModel.DataAnnotations;
using Aspenhealth.Core;

namespace Aspenhealth.Domain.Settings;

public class Setting : IEntity<Guid>
{
    public virtual Guid Id { get; set; }

    [Required]
    [MaxLength(SettingConsts.MaxNameLength)]
    public virtual string Name { get; set; } = default!;

    [Required]
    [MaxLength(SettingConsts.MaxValueLength)]
    public virtual string Value { get; set; } = default!;

    [MaxLength(SettingConsts.MaxProviderNameLength)]
    public virtual string? ProviderName { get; set; }

    [MaxLength(SettingConsts.MaxProviderKeyLength)]
    public virtual string? ProviderKey { get; set; }

    protected Setting()
    {
    }

    public Setting(Guid id, string name, string value, string? providerName = null, string? providerKey = null)
    {
        Id = id;
        Name = name;
        Value = value;
        ProviderName = providerName;
        ProviderKey = providerKey;
    }
}
