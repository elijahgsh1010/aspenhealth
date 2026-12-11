using Aspenhealth.Application.Medical;
using Aspenhealth.Domain.Shared;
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

    [Fact]
    public async Task Should_Get_All_Vaccinations()
    {
        // act
        var result = await _medicalAppService.GetAllVaccinations();

        // assert
        result.Count.ShouldBe(11);
        var shingles = result.Single(x => x.Name.Contains("RHZV"));
        shingles.HsgCap.ShouldBeNull();
        shingles.MerdekaBlueOrangeCap.ShouldBe(75m);
        shingles.FromAge.ShouldBe(60);

        var hpv = result.Single(x => x.Name.Contains("HPV2"));
        hpv.Gender.ShouldBe(Gender.Female);
        hpv.ToAge.ShouldBe(26);
        hpv.NeedsConfirmation.ShouldBeFalse();
    }
}