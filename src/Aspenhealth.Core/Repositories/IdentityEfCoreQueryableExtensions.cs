using Microsoft.AspNetCore.Identity;

namespace Aspenhealth.Core.Repositories;

public static class IdentityEfCoreQueryableExtensions
{
    public static IQueryable<IdentityRole> IncludeDetails(this IQueryable<IdentityRole> queryable, bool include = true)
    {
        if (!include)
        {
            return queryable;
        }

        return queryable;
    }
    
}
