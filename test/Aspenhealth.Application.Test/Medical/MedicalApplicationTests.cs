using Aspenhealth.Application.Medical;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Shouldly;
using Xunit;

namespace Aspenhealth.Application.Test.Medical;

public class MedicalApplicationTest : IClassFixture<DbFixture>
{
    private readonly MedicalAppService _medicalAppService;
    
    public MedicalApplicationTest(DbFixture dbFixture)
    {
        // The real service, not the fixture's fake: these tests check the files the Host serves.
        _medicalAppService = new MedicalAppService(dbFixture.ServiceProvider.GetRequiredService<IWebHostEnvironment>());
        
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
        result.Count.ShouldBe(298);
    }
}