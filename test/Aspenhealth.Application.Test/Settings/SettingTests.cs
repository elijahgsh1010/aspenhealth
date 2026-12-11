using Aspenhealth.Core.Repositories;
using Aspenhealth.Core.Settings;
using Aspenhealth.Core.Uow;
using Aspenhealth.Domain.Settings;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Shouldly;
using Xunit;

namespace Aspenhealth.Application.Test.Settings;

public class SettingTests : IClassFixture<DbFixture>
{
    private readonly DbFixture _fixture;

    public SettingTests(DbFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    public async Task Returns_default_value_when_nothing_is_saved()
    {
        using var scope = _fixture.ServiceProvider.CreateScope();
        var settingProvider = scope.ServiceProvider.GetRequiredService<ISettingProvider>();

        (await settingProvider.GetOrNullAsync(TestSettings.WithDefault)).ShouldBe("default-value");
        (await settingProvider.GetOrNullAsync(TestSettings.NoDefault)).ShouldBeNull();
    }

    [Fact]
    public async Task Configuration_overrides_default_value()
    {
        using var scope = _fixture.ServiceProvider.CreateScope();
        var settingProvider = scope.ServiceProvider.GetRequiredService<ISettingProvider>();

        (await settingProvider.GetOrNullAsync(TestSettings.FromConfiguration)).ShouldBe("config-value");
    }

    [Fact]
    public async Task Saved_global_value_overrides_configuration_and_default()
    {
        using var scope = _fixture.ServiceProvider.CreateScope();
        var settingManager = scope.ServiceProvider.GetRequiredService<ISettingManager>();
        var settingProvider = scope.ServiceProvider.GetRequiredService<ISettingProvider>();

        await settingManager.SetGlobalAsync(TestSettings.ConfigurationAndGlobal, "saved-value");

        (await settingProvider.GetOrNullAsync(TestSettings.ConfigurationAndGlobal)).ShouldBe("saved-value");
        (await settingManager.GetOrNullGlobalAsync(TestSettings.ConfigurationAndGlobal)).ShouldBe("saved-value");
    }

    [Fact]
    public async Task Setting_a_value_twice_updates_the_same_row()
    {
        using var scope = _fixture.ServiceProvider.CreateScope();
        var settingManager = scope.ServiceProvider.GetRequiredService<ISettingManager>();

        await settingManager.SetGlobalAsync(TestSettings.Updated, "first");
        await settingManager.SetGlobalAsync(TestSettings.Updated, "second");

        (await settingManager.GetOrNullGlobalAsync(TestSettings.Updated)).ShouldBe("second");
        (await CountRowsAsync(scope, TestSettings.Updated)).ShouldBe(1);
    }

    [Fact]
    public async Task Setting_the_fallback_value_removes_the_saved_row()
    {
        using var scope = _fixture.ServiceProvider.CreateScope();
        var settingManager = scope.ServiceProvider.GetRequiredService<ISettingManager>();
        var settingProvider = scope.ServiceProvider.GetRequiredService<ISettingProvider>();

        await settingManager.SetGlobalAsync(TestSettings.Cleared, "something-else");
        (await CountRowsAsync(scope, TestSettings.Cleared)).ShouldBe(1);

        await settingManager.SetGlobalAsync(TestSettings.Cleared, "default-value");

        (await CountRowsAsync(scope, TestSettings.Cleared)).ShouldBe(0);
        (await settingProvider.GetOrNullAsync(TestSettings.Cleared)).ShouldBe("default-value");
    }

    [Fact]
    public async Task Setting_null_clears_the_saved_value()
    {
        using var scope = _fixture.ServiceProvider.CreateScope();
        var settingManager = scope.ServiceProvider.GetRequiredService<ISettingManager>();

        await settingManager.SetGlobalAsync(TestSettings.NullCleared, "saved");
        await settingManager.SetGlobalAsync(TestSettings.NullCleared, null);

        (await CountRowsAsync(scope, TestSettings.NullCleared)).ShouldBe(0);
        (await settingManager.GetOrNullGlobalAsync(TestSettings.NullCleared)).ShouldBeNull();
    }

    [Fact]
    public async Task Encrypted_setting_is_stored_encrypted_and_read_back_in_plain_text()
    {
        using var scope = _fixture.ServiceProvider.CreateScope();
        var settingManager = scope.ServiceProvider.GetRequiredService<ISettingManager>();
        var settingProvider = scope.ServiceProvider.GetRequiredService<ISettingProvider>();

        await settingManager.SetGlobalAsync(TestSettings.Secret, "p@ssw0rd");

        (await settingProvider.GetOrNullAsync(TestSettings.Secret)).ShouldBe("p@ssw0rd");
        (await settingManager.GetOrNullGlobalAsync(TestSettings.Secret)).ShouldBe("p@ssw0rd");

        var stored = await GetStoredValueAsync(scope, TestSettings.Secret);
        stored.ShouldNotBeNull();
        stored.ShouldNotBe("p@ssw0rd");
    }

    [Fact]
    public async Task Setting_restricted_to_global_provider_ignores_configuration_and_default()
    {
        using var scope = _fixture.ServiceProvider.CreateScope();
        var settingManager = scope.ServiceProvider.GetRequiredService<ISettingManager>();
        var settingProvider = scope.ServiceProvider.GetRequiredService<ISettingProvider>();

        (await settingProvider.GetOrNullAsync(TestSettings.GlobalOnly)).ShouldBeNull();

        await settingManager.SetGlobalAsync(TestSettings.GlobalOnly, "saved");

        (await settingProvider.GetOrNullAsync(TestSettings.GlobalOnly)).ShouldBe("saved");
    }

    [Fact]
    public async Task GetAll_by_names_returns_the_effective_values()
    {
        using var scope = _fixture.ServiceProvider.CreateScope();
        var settingProvider = scope.ServiceProvider.GetRequiredService<ISettingProvider>();

        var values = await settingProvider.GetAllAsync(new[] { TestSettings.WithDefault, TestSettings.FromConfiguration, TestSettings.NoDefault });

        values.Single(x => x.Name == TestSettings.WithDefault).Value.ShouldBe("default-value");
        values.Single(x => x.Name == TestSettings.FromConfiguration).Value.ShouldBe("config-value");
        values.Single(x => x.Name == TestSettings.NoDefault).Value.ShouldBeNull();
    }

    [Fact]
    public async Task Undefined_setting_reads_as_null_but_cannot_be_set()
    {
        using var scope = _fixture.ServiceProvider.CreateScope();
        var settingManager = scope.ServiceProvider.GetRequiredService<ISettingManager>();
        var settingProvider = scope.ServiceProvider.GetRequiredService<ISettingProvider>();

        (await settingProvider.GetOrNullAsync("Test.DoesNotExist")).ShouldBeNull();

        await Should.ThrowAsync<InvalidOperationException>(
            () => settingManager.SetGlobalAsync("Test.DoesNotExist", "x"));
    }

    [Fact]
    public async Task Default_value_cannot_be_changed_through_the_manager()
    {
        using var scope = _fixture.ServiceProvider.CreateScope();
        var settingManager = scope.ServiceProvider.GetRequiredService<ISettingManager>();

        await Should.ThrowAsync<InvalidOperationException>(
            () => settingManager.SetAsync(TestSettings.WithDefault, "x", DefaultValueSettingValueProvider.ProviderName, null));
    }

    [Fact]
    public async Task Manager_reads_values_without_fallback()
    {
        using var scope = _fixture.ServiceProvider.CreateScope();
        var settingManager = scope.ServiceProvider.GetRequiredService<ISettingManager>();

        (await settingManager.GetOrNullGlobalAsync(TestSettings.FromConfiguration, fallback: false)).ShouldBeNull();
        (await settingManager.GetOrNullGlobalAsync(TestSettings.FromConfiguration)).ShouldBe("config-value");
    }

    [Fact]
    public async Task Deleting_a_provider_removes_all_its_values()
    {
        using var scope = _fixture.ServiceProvider.CreateScope();
        var settingManager = scope.ServiceProvider.GetRequiredService<ISettingManager>();

        var store = scope.ServiceProvider.GetRequiredService<ISettingManagementStore>();
        await store.SetAsync(TestSettings.Deleted, "a", "Test.Provider", "key-1");
        await store.SetAsync(TestSettings.DeletedToo, "b", "Test.Provider", "key-1");
        (await store.GetListAsync("Test.Provider", "key-1")).Count.ShouldBe(2);

        await settingManager.DeleteAsync("Test.Provider", "key-1");

        (await store.GetListAsync("Test.Provider", "key-1")).ShouldBeEmpty();
    }

    private static async Task<int> CountRowsAsync(IServiceScope scope, string name)
    {
        var uowManager = scope.ServiceProvider.GetRequiredService<IUnitOfWorkManager>();
        var repository = scope.ServiceProvider.GetRequiredService<IRepository<Setting, Guid>>();

        using var uow = uowManager.Begin();
        var count = await (await repository.GetQueryableAsync()).CountAsync(x => x.Name == name);
        await uow.CompleteAsync();
        return count;
    }

    private static async Task<string?> GetStoredValueAsync(IServiceScope scope, string name)
    {
        var uowManager = scope.ServiceProvider.GetRequiredService<IUnitOfWorkManager>();
        var repository = scope.ServiceProvider.GetRequiredService<IRepository<Setting, Guid>>();

        using var uow = uowManager.Begin();
        var value = await (await repository.GetQueryableAsync())
            .Where(x => x.Name == name)
            .Select(x => x.Value)
            .FirstOrDefaultAsync();
        await uow.CompleteAsync();
        return value;
    }
}
