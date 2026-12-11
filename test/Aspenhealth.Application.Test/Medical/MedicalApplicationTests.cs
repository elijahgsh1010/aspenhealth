using Aspenhealth.Application.Medical;
using Microsoft.Extensions.DependencyInjection;
using Shouldly;
using Xunit;

namespace Aspenhealth.Application.Test.Medical;

public class MedicalApplicationTest : IClassFixture<DbFixture>
{
    private readonly MedicalAppService _medicalAppService;
    
    public MedicalApplicationTest(DbFixture dbFixture)
    {
        _medicalAppService = dbFixture.ServiceProvider.GetRequiredService<MedicalAppService>();
        
    }

    [Fact]
    public async Task Should_Get_All_Medical_Condition()
    {
        // arrange
        
        // act
        var result = await _medicalAppService.GetAllMedicalCondition();

        // assert
        result.Count.ShouldBe(44);
    }
    
    [Fact]
    public async Task Should_Get_All_Drugs()
    {
        // act
        var result = await _medicalAppService.GetAllDrugs();

        // assert
        result.Count.ShouldBe(307);
    }
}