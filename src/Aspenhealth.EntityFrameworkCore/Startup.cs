using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Aspenhealth.EntityFrameworkCore;

public static class Startup
{
    public static IServiceCollection AddDbContext(this IServiceCollection services, IConfiguration config)
    {
        return services.AddDbContext<ApplicationDbContext>((sp, options) =>
        {
            options.UseSqlServer(config.GetSection("ConnectionStrings:Default").Value);
        });
    }
}