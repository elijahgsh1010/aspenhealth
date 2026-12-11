using Aspenhealth.Domain;
using Aspenhealth.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using OpenIddict.Abstractions;
using OpenIddict.Core;
using OpenIddict.EntityFrameworkCore.Models;
using Serilog;
using Serilog.Events;

namespace Aspenhealth.DbMigrator;

public class Program
{
    static async Task Main(string[] args)
    {
        Log.Logger = new LoggerConfiguration()
            .MinimumLevel.Information()
            .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
            .Enrich.FromLogContext()
            .WriteTo.Async(c => c.File("Logs/logs.txt"))
            .WriteTo.Async(c => c.Console())
            .CreateLogger();
        
        using IHost host = Host.CreateDefaultBuilder(args)
            .ConfigureServices(services =>
            {
                services.AddSingleton<ApplicationDbContext>();
                services.AddIdentity<AppUser, IdentityRole>()
                    .AddRoles<IdentityRole>()
                    .AddEntityFrameworkStores<ApplicationDbContext>()
                    .AddDefaultTokenProviders();
                services.AddOpenIddict().AddCore(options =>
                {
                    // Use the built-in OpenIddictEntityFrameworkCoreApplication entity
                    options.UseEntityFrameworkCore().UseDbContext<ApplicationDbContext>();
                });
                var configuration = BuildConfiguration();
                services.AddDbContext<ApplicationDbContext>((sp, options) =>
                {
                    options.UseSqlServer(configuration.GetSection("ConnectionStrings:Default").Value);
                });
            })
            .Build();
        
        using (var scope = host.Services.CreateScope())
        {
            var services = scope.ServiceProvider;

            try
            {
                var context = services.GetRequiredService<ApplicationDbContext>();
                
                await context.Database.MigrateAsync(); // apply all migrations
                
                var configuration =  services.GetRequiredService<IConfiguration>();
                var configurationSection = configuration.GetSection("OpenIddict:Applications");
                var applicationManager = services.GetRequiredService<IOpenIddictApplicationManager>();
                var scopeManager = services.GetRequiredService<IOpenIddictScopeManager>();
               
                // seed admin user and admin role
                var userRoleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
                if (!await userRoleManager.RoleExistsAsync("Admin"))
                {
                    await userRoleManager.CreateAsync(new IdentityRole("Admin"));
                }
        
                var userManager = services.GetRequiredService<UserManager<AppUser>>();
                if ((await userManager.FindByNameAsync("admin")) == null)
                {
                    var user = new AppUser()
                    {
                        UserName = "admin",
                        Email = "admin@example.io",
                        EmailConfirmed = true,
                        IsActive = true,
                        Name = "admin",
                        CreationTime = DateTime.Now
                    }; 
                    await userManager.CreateAsync(user, "1q2w3E*");
                    await userManager.AddToRoleAsync(user, "Admin");
                }
                
                if (await scopeManager.FindByNameAsync("Snow") == null)
                {
                    await scopeManager.CreateAsync(new OpenIddictScopeDescriptor
                    {
                        Name = "Snow",
                        DisplayName = "Snow API",
                        Resources =
                        {
                            "Snow"
                        }
                    });
                }
                
                if ((await applicationManager.FindByClientIdAsync(configurationSection["Snow_Swagger:ClientId"]?? "")) == null)
                {
                    var commonScopes = new List<string>
                    {
                        OpenIddictConstants.Permissions.Scopes.Address,
                        OpenIddictConstants.Permissions.Scopes.Email,
                        OpenIddictConstants.Permissions.Scopes.Phone,
                        OpenIddictConstants.Permissions.Scopes.Profile,
                        OpenIddictConstants.Permissions.Scopes.Roles,
                        "Snow"
                    };
                    
                    var swaggerRootUrl = configurationSection["Snow_Swagger:RootUrl"]?.TrimEnd('/');
                    
                    var app = new OpenIddictApplicationDescriptor()
                    {
                        ClientId = configurationSection["Snow_Swagger:ClientId"],
                        ClientType = OpenIddictConstants.ClientTypes.Confidential,
                        ClientSecret = configurationSection["Snow_Swagger:ClientSecret"] ?? "1q2w3e*",
                        ConsentType = OpenIddictConstants.ConsentTypes.Implicit,
                        DisplayName = "Snow Application",
                        Permissions =
                        {
                            OpenIddictConstants.Permissions.GrantTypes.Password,
                            OpenIddictConstants.Permissions.GrantTypes.ClientCredentials,
                            OpenIddictConstants.Permissions.GrantTypes.AuthorizationCode,
                            // Grant permission to use the token endpoint
                            OpenIddictConstants.Permissions.Endpoints.Token,
                            OpenIddictConstants.GrantTypes.AuthorizationCode,
                            OpenIddictConstants.GrantTypes.Password,
                            OpenIddictConstants.GrantTypes.ClientCredentials,
                            OpenIddictConstants.GrantTypes.RefreshToken,
                            "LinkLogin",
                            "Impersonation"
                        }
                    };
                    
                    Uri.TryCreate(swaggerRootUrl, UriKind.Absolute, out var uri);
                    app.RedirectUris.Add(uri ?? new Uri(""));
                    
                    var buildInScopes = new[] {
                        OpenIddictConstants.Permissions.Scopes.Address, OpenIddictConstants.Permissions.Scopes.Email,
                        OpenIddictConstants.Permissions.Scopes.Phone, OpenIddictConstants.Permissions.Scopes.Profile,
                        OpenIddictConstants.Permissions.Scopes.Roles
                    };
                    
                    foreach (var s in commonScopes)
                    {
                        if (buildInScopes.Contains(s))
                        {
                            app.Permissions.Add(s);
                        }
                        else
                        {
                            app.Permissions.Add(OpenIddictConstants.Permissions.Prefixes.Scope + s);
                        }
                    }
                    
                    await applicationManager.CreateAsync(app);
                }
            }
            catch (Exception ex)
            {
                Log.Fatal(ex, ex.Message);
            }
        }
        
    }
    
    private static IConfigurationRoot BuildConfiguration()
    {
        var builder = new ConfigurationBuilder()
            // .SetBasePath(Path.Combine(Directory.GetCurrentDirectory(), "../../../"))
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: false);

        return builder.Build();
    }
}
