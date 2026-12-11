using Aspenhealth.Application.Contract.Samples;
using Aspenhealth.Application.Test;
using Aspenhealth.Core.Repositories;
using Aspenhealth.Core.Uow;
using Aspenhealth.Domain.Samples;
using Aspenhealth.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Shouldly;
using Xunit;


public class SampleApplicationTests : IClassFixture<DbFixture>
{
    private ServiceProvider _serviceProvider;
    private ApplicationDbContext _dbContext;
    private readonly IRepository<Sample, Guid> _sampleRepository;
    protected readonly IUnitOfWorkManager UnitOfWorkManager;
    private readonly ISampleAppService _sampleAppService;
    
    public SampleApplicationTests(DbFixture fixture)
    {
        _serviceProvider = fixture.ServiceProvider;
        _dbContext = fixture.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        UnitOfWorkManager = fixture.ServiceProvider.GetRequiredService<IUnitOfWorkManager>();
        _sampleRepository = fixture.ServiceProvider.GetRequiredService<IRepository<Sample, Guid>>();
        _sampleAppService = fixture.ServiceProvider.GetRequiredService<ISampleAppService>();
    }

    [Fact]
    public async Task Sample_Test()
    {
        // arrange
        using var uow = UnitOfWorkManager.Begin();
        
        await _sampleAppService.Create(new CreateSampleInput()
        {
            Title = "Sample",
            Description = "Sample Description"
        });

        await uow.SaveChangesAsync();

        // act
        var result = await (await _sampleRepository.GetQueryableAsync()).FirstOrDefaultAsync();

        // assert
        result.ShouldNotBeNull();
        result.Title.ShouldBe("Sample");
        result.Description.ShouldBe("Sample Description");
        
        await uow.CompleteAsync();
    }
}