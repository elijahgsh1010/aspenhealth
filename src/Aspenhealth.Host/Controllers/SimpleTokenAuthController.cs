using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Aspenhealth.Core.Exceptions;
using Aspenhealth.Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace Aspenhealth.Controllers;


[AllowAnonymous]
[ApiController]
[Route("[controller]")]
public class SimpleTokenAuthController : ControllerBase
{
    private readonly TokenAuthConfiguration _tokenAuthConfiguration;
    protected IConfiguration Configuration;
    protected readonly UserManager<AppUser> UserManager;
    protected readonly RoleManager<IdentityRole> RoleManager;
    
    public SimpleTokenAuthController(IOptions<TokenAuthConfiguration> tokenAuthConfiguration, IConfiguration configuration, UserManager<AppUser> userManager, RoleManager<IdentityRole> roleManager)
    {
        _tokenAuthConfiguration = tokenAuthConfiguration.Value;
        Configuration = configuration;
        UserManager = userManager;
        RoleManager = roleManager;
    }

    [HttpPost]
    [Route("Login")]
    public async Task<string> Login(LoginInput input)
    {
        var user = await UserManager.FindByNameAsync(input.UsernameOrEmail) ?? await UserManager.FindByEmailAsync(input.UsernameOrEmail);
        
        if (user is null || !await UserManager.CheckPasswordAsync(user, input.Password))
        {
            throw new UserFriendlyException("Authentication Failed");
        }

        var token = CreateAccessToken(CreateJwtClaims(user, await UserManager.GetRolesAsync(user)));
        
        return token;
    }
    
    [HttpGet]
    [Route("GetToken")]
    public string GetToken()
    {
        var expiration = TimeSpan.FromDays(365);
        return CreateAccessToken(CreateJwtClaims(), expiration);
    }
    
    private string CreateAccessToken(IEnumerable<Claim> claims, TimeSpan? expiration = null)
    {
        var now = DateTime.Now;
        var maxClockSkewAllowed = 10;
        var jwtSecurityToken = new JwtSecurityToken( 
            issuer: _tokenAuthConfiguration.Issuer,
            audience: _tokenAuthConfiguration.Audience,
            claims: claims,
            notBefore: now.Add(TimeSpan.FromMinutes(-maxClockSkewAllowed)),
            expires: now.Add(expiration ?? TimeSpan.FromDays(365)),
            signingCredentials: _tokenAuthConfiguration.SigningCredentials
        );

        return new JwtSecurityTokenHandler().WriteToken(jwtSecurityToken);
    }
    
    private List<Claim> CreateJwtClaims(AppUser user = null, IList<string> roles = null)
    {
        var defaultClaims = new List<Claim>() {
            new Claim(ClaimTypes.Name, user?.Name ?? "Snow"),
            new Claim(JwtRegisteredClaimNames.Sub, "Snow"),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new Claim(JwtRegisteredClaimNames.Iat, DateTimeOffset.Now.ToUnixTimeSeconds().ToString(), ClaimValueTypes.Integer64)
        };
        
        defaultClaims.AddRange(roles?.Select(role => new Claim(ClaimTypes.Role, role)) ?? Array.Empty<Claim>());
        
        return defaultClaims;
    }
    
}

public class LoginInput
{
    public string UsernameOrEmail { get; set; }
    public string Password { get; set; }
}