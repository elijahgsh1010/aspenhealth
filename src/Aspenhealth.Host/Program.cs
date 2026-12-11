using Aspenhealth;
using Aspenhealth.Application.Billing;
using Aspenhealth.Application.Contract.Samples;
using Aspenhealth.Application.Mappers;
using Aspenhealth.Application.Medical;
using Aspenhealth.Application.Samples;
using Aspenhealth.Core;
using Aspenhealth.Core.Caching;
using Aspenhealth.Core.Repositories;
using Aspenhealth.Core.Uow;
using Aspenhealth.Core.Utility;
using Aspenhealth.Domain;
using Aspenhealth.Domain.Settings;
using Aspenhealth.EntityFrameworkCore;
using AutoMapper;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Net.Http.Headers;
using Microsoft.OpenApi;
using OpenIddict.Abstractions;
using OpenIddict.Core;
using OpenIddict.Validation.AspNetCore;
using Serilog;
using Serilog.Events;

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
    .Enrich.FromLogContext()
    .WriteTo.Async(c => c.File("Logs/logs.txt"))
    .WriteTo.Async(c => c.Console())
    .CreateLogger();

var builder = WebApplication.CreateBuilder(args);
builder.Logging.AddSerilog(Log.Logger);

builder.Services.AddIdentity<AppUser, IdentityRole>()
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();

builder.Services.AddAuthAndSwagger(builder.Configuration);

builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    var connectionString = builder.Configuration.GetConnectionString("Default");
    options.UseSqlServer(connectionString, op => op.CommandTimeout(60));
    options.UseOpenIddict();
});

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

builder.Services.AddTransient<BillingAppService>();
builder.Services.AddTransient<MedicalAppService>();

builder.Services.AddDistributedCaching(builder.Configuration);
builder.Services.AddSettings();

builder.Services.AddCors(options =>
{
    options.AddPolicy("Default", builder =>
    {
        builder
            .SetIsOriginAllowed(_ => true)
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
    });
});

var mapper = MappingProfile.InitializeAutoMapper().CreateMapper();
builder.Services.AddTransient<IMapper>(_ => mapper);

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddControllers();
builder.Services.AddServices();

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo { Title = "Snow API", Version = "v1" });
    options.DocInclusionPredicate((docName, description) => true);
    options.CustomSchemaIds(type => type.FullName);
   
    options.AddSecurityDefinition("oauth", new OpenApiSecurityScheme
        {
            Type = SecuritySchemeType.OAuth2,
            In = ParameterLocation.Header,
            Name = HeaderNames.Authorization,
            Flows = new OpenApiOAuthFlows
            {
                ClientCredentials = new OpenApiOAuthFlow
                {
                    // AuthorizationUrl = new Uri($"{configuration["AuthServer:Authority"]?.EnsureEndsWith('/')}connect/authorize"),
                    Scopes = new Dictionary<string, string>
                    {
                        {"Snow", "Snow API"},
                    },
                    TokenUrl = new Uri($"https://localhost:7242/connect/token"),
                },
            },
        }
    );
    options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("oauth", document)] = ["api"]
    });
});

builder.Services.ConfigureApplicationCookie(options =>
{
    options.ForwardDefaultSelector = ctx =>
    {
        string authorization = ctx.Request.Headers.Authorization;
        if (!authorization.IsNullOrWhiteSpace() && authorization.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
        {
            return "Bearer";
        }

        return null;
    };
});

builder.Services.AddOpenIddict()
    .AddCore(options =>
    {
        options.UseEntityFrameworkCore().UseDbContext<ApplicationDbContext>();
    })
    .AddServer(options =>
    {
        options.AllowClientCredentialsFlow();
        options.SetTokenEndpointUris("connect/token");
        options.AddEphemeralEncryptionKey().AddEphemeralSigningKey();
        options.DisableAccessTokenEncryption();
        options.UseAspNetCore().EnableTokenEndpointPassthrough();
        options.SetIssuer("https://localhost:7242");
    })
    .AddValidation(options =>
    {
        options.AddAudiences("Snow");
        options.UseLocalServer();
        options.UseAspNetCore();
    });


var app = builder.Build();

app.UseCors("Default");

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c => {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "ApiPlayground v1");
        c.InjectJavascript("/custom-swagger.js");
        c.OAuthClientId("Snow");
        c.OAuthClientSecret("den");
        c.ConfigObject.AdditionalItems.Add("persistAuthorization", "true");
    });
}

app.UseDeveloperExceptionPage();
app.UseStatusCodePagesWithReExecute("/error");

app.UseStaticFiles();   
app.UseHttpsRedirection();
app.UseAuthentication();

app.Use(async (ctx, next) =>
{
    if (ctx.User.Identity?.IsAuthenticated != true)
    {
        var result = await ctx.AuthenticateAsync(OpenIddictValidationAspNetCoreDefaults.AuthenticationScheme);
        if (result.Succeeded && result.Principal != null)
        {
            ctx.User = result.Principal;
        }
    }

    await next();
});

app.UseAuthorization();
app.MapAuthorizationEndpoints();
app.MapControllers();

app.Run();