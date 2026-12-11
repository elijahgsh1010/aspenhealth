namespace Aspenhealth.Core.Repositories;

public interface IServiceProviderAccessor
{
    public IServiceProvider ServiceProvider { get; set; }
}