namespace Aspenhealth.Application.Contract.Samples;

public interface ISampleAppService : ITransientDependency
{
    Task Create(CreateSampleInput input);
}