using Aspenhealth.Application.Billing;
using Aspenhealth.Application.Contract.Samples;
using Aspenhealth.Application.Mappers;
using Aspenhealth.Application.Medical;
using Aspenhealth.Application.Samples;
using Aspenhealth.Application.Test.Mocks;
using Aspenhealth.Core;
using Aspenhealth.Application.Test.Settings;
using Aspenhealth.Core.Caching;
using Aspenhealth.Core.Repositories;
using Aspenhealth.Core.Settings;
using Aspenhealth.Domain.Settings;
using Aspenhealth.Core.Uow;
using Aspenhealth.Core.Utility;
using Aspenhealth.Domain;
using Aspenhealth.EntityFrameworkCore;
using AutoMapper;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Aspenhealth.Application.Test;

public class DbFixture
{
    public ServiceProvider ServiceProvider { get; private set; }
    
    public DbFixture()
    {
        var serviceCollection = new ServiceCollection();
        
        var builder = WebApplication.CreateBuilder();
        builder.Configuration.AddJsonFile("appsettings.json", true);
        
        var connection = CreateDatabaseAndGetConnection();
        builder.Services.AddDbContext<ApplicationDbContext>(options => options.UseSqlite(connection), ServiceLifetime.Singleton);

        foreach (var entityType in DbContextHelper.GetEntityTypes(typeof(ApplicationDbContext)))
        {
            var primaryKeyType = EntityHelper.FindPrimaryKeyType(entityType);
        
            builder.Services.AddDefaultRepository(entityType, typeof(EfCoreRepository<,,>).MakeGenericType(typeof(ApplicationDbContext), entityType, primaryKeyType));
        }
        
        builder.Services.AddSingleton(typeof(IAmbientScopeProvider<>), typeof(AmbientDataContextAmbientScopeProvider<>));
        builder.Services.AddSingleton<IAmbientDataContext, AsyncLocalAmbientDataContext>();
        builder.Services.AddSingleton<IAmbientUnitOfWork, AmbientUnitOfWork>();
        builder.Services.AddSingleton<IUnitOfWorkManager, UnitOfWorkManager>();
        builder.Services.AddTransient<IDbContextProvider<ApplicationDbContext>, UnitOfWorkDbContextProvider<ApplicationDbContext>>();
        builder.Services.AddSingleton<IEntityChangeTrackingProvider, EntityChangeTrackingProvider>();
        builder.Services.AddTransient<IUnitOfWorkEventPublisher, NullUnitOfWorkEventPublisher>();
        builder.Services.AddTransient<ICancellationTokenProvider, NullCancellationTokenProvider>();
        builder.Services.AddTransient<IUnitOfWork, UnitOfWork>();
        
        builder.Services.AddSingleton<IWebHostEnvironment>(new FakeWebHostEnvironment
        {
            WebRootPath = Path.Combine(AppContext.BaseDirectory, "wwwroot")
        });
        builder.Services.AddTransient<BillingAppService>();
        builder.Services.AddTransient<MedicalAppService, FakeMedicalAppService>();
        
        builder.Configuration.AddInMemoryCollection(new Dictionary<string, string?>
        {
            // The Host appsettings.json is copied next to the tests and names a Redis server: tests must not use it.
            ["Redis:Configuration"] = "",
            ["Settings:Test.FromConfiguration"] = "config-value",
            ["Settings:Test.ConfigurationAndGlobal"] = "config-value",
            ["Settings:Test.GlobalOnly"] = "config-value",
            ["Settings:Test.ConfigOnly"] = "config-value",
        });
        builder.Services.AddDistributedCaching(builder.Configuration);
        builder.Services.AddSettings();
        builder.Services.AddTransient<TestSettingDefinitionProvider>();
        builder.Services.Configure<AbpSettingOptions>(options => options.DefinitionProviders.Add<TestSettingDefinitionProvider>());

        builder.Services.AddIdentity<AppUser, IdentityRole>()
            .AddEntityFrameworkStores<ApplicationDbContext>()
            .AddDefaultTokenProviders();
        
        var mapper = MappingProfile.InitializeAutoMapper().CreateMapper();
        builder.Services.AddTransient<IMapper>(_ => mapper);

        builder.Services.AddTransient<ISampleAppService, SampleAppService>();
        
        ServiceProvider = builder.Services.BuildServiceProvider();
    }
    
    private static SqliteConnection CreateDatabaseAndGetConnection()
    {
        var connection = new SqliteConnection("Data Source=:memory:");
        connection.Open();
        
        connection.CreateFunction("newsequentialid", () => Guid.NewGuid());

        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlite(connection)
            .Options;

        using (var context = new ApplicationDbContext(options))
        {
            context.GetService<IRelationalDatabaseCreator>().CreateTables();
        }

        return connection;
    }
}