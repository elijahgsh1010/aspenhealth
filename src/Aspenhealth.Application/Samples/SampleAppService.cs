using Aspenhealth.Application.Contract.Samples;
using Aspenhealth.Core.Repositories;
using Aspenhealth.Core.Uow;
using Aspenhealth.Domain.Samples;
using AutoMapper;

namespace Aspenhealth.Application.Samples;

public class SampleAppService : ISampleAppService
{
    protected IUnitOfWorkManager UnitOfWorkManager;
    protected IMapper Mapper;
    private readonly IRepository<Sample, Guid> _sampleRepository;
    
    public SampleAppService(
        IUnitOfWorkManager unitOfWorkManager
        , IRepository<Sample, Guid> sampleRepository
        , IMapper mapper
        )
    {
        UnitOfWorkManager = unitOfWorkManager;
        _sampleRepository = sampleRepository;
        Mapper = mapper;
    }

    public virtual async Task Create(CreateSampleInput input)
    {
        using var uow = UnitOfWorkManager.Begin();

        var sample = Mapper.Map<CreateSampleInput, Sample>(input);

        sample = await _sampleRepository.InsertAsync(sample);

        await uow.CompleteAsync();
    }
    
}