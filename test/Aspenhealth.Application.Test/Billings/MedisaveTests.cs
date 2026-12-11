using Aspenhealth.Application.Billing;
using Aspenhealth.Application.Contract.Conditions;
using Aspenhealth.Application.Contract.Visits;
using Aspenhealth.Domain.Shared;
using Microsoft.Extensions.DependencyInjection;
using Shouldly;
using Xunit;
using static Aspenhealth.Application.Test.Mocks.FakeMedicalAppService;

namespace Aspenhealth.Application.Test.Billings;

public class MedisaveTests : IClassFixture<DbFixture>
{
    private readonly BillingAppService _billingAppService;

    public MedisaveTests(DbFixture fixture)
    {
        _billingAppService = fixture.ServiceProvider.GetRequiredService<BillingAppService>();
    }

    private static CreateDiagnosisDto Diagnosis(long conceptId, params long[] drugIds) => new()
    {
        ConceptId = conceptId,
        Prescriptions = drugIds.Select(id => new PrescriptionDto { DrugId = id }).ToList()
    };

    private static CreateVisitDto Visit(ChasCardTier card, bool isHsg, decimal balance,
        params CreateDiagnosisDto[] diagnoses) => new()
    {
        Age = 30,
        ChasCardTier = card,
        IsHsg = isHsg,
        MedisaveBalance = balance,
        Diagnoses = diagnoses.ToList()
    };

    // net payable 33.42 enrolled, 119.71 not enrolled (15% of it is 17.96 in cash)
    [Theory]
    [InlineData(true, 1000, 33.42, 0)]
    [InlineData(true, 20, 20, 13.42)]
    [InlineData(true, 0, 0, 33.42)]
    [InlineData(false, 1000, 101.75, 17.96)]
    public async Task Medisave_Pays_The_Chronic_Part(bool isHsg, decimal balance, decimal medisave, decimal cash)
    {
        var result = await _billingAppService.Calculate(
            Visit(ChasCardTier.Orange, isHsg, balance, Diagnosis(Hypertension, ListedTablet, Pen)));

        result.MedisaveDeduction.ShouldBe(medisave);
        result.CashPayable.ShouldBe(cash);
    }

    [Fact]
    public async Task Medisave_Does_Not_Pay_An_Acute_Visit()
    {
        var result = await _billingAppService.Calculate(Visit(ChasCardTier.Orange, true, 1000m, Diagnosis(Cold)));

        result.MedisaveDeduction.ShouldBe(0m);
        result.CashPayable.ShouldBe(result.NetPayable);
    }

    // The chronic consultation is fully subsidised, so all that is left to pay is the acute drug.
    [Fact]
    public async Task Medisave_Does_Not_Pay_The_Acute_Part_Of_A_Chronic_Visit()
    {
        var result = await _billingAppService.Calculate(Visit(ChasCardTier.Blue, false, 1000m,
            Diagnosis(Hypertension),
            Diagnosis(Cold, Pen)));

        result.NetPayable.ShouldBe(115.79m);
        result.MedisaveDeduction.ShouldBe(0m);
        result.CashPayable.ShouldBe(115.79m);
    }

    // No card: 23.98 consultation + 134.29 pen are chronic, nothing is subsidised.
    [Fact]
    public async Task Medisave_Works_Without_A_Chas_Card()
    {
        var result = await _billingAppService.Calculate(
            Visit(ChasCardTier.None, true, 1000m, Diagnosis(Hypertension, Pen)));

        result.MedisaveDeduction.ShouldBe(result.NetPayable);
        result.CashPayable.ShouldBe(0m);
    }

    // Healthier SG covers the consultation and the cold drug, so only 25% of the pen is left, all of it chronic.
    [Fact]
    public async Task Medisave_Pays_The_Chronic_Part_When_Hsg_Covers_The_Acute_Drug()
    {
        var result = await _billingAppService.Calculate(Visit(ChasCardTier.Orange, true, 1000m,
            Diagnosis(Hypertension, Pen),
            Diagnosis(Cold, Panadol)));

        result.NetPayable.ShouldBe(30.80m);
        result.MedisaveDeduction.ShouldBe(30.80m);
        result.CashPayable.ShouldBe(0m);
    }

    [Theory]
    [InlineData(VisitType.Acute, 2026, 0)]
    [InlineData(VisitType.Chronic, 2026, 500)]
    [InlineData(VisitType.Complex, 2026, 700)]
    [InlineData(VisitType.Chronic, 2027, 700)]
    [InlineData(VisitType.Complex, 2027, 1000)]
    public void Annual_Limit_Depends_On_Visit_Type_And_Year(VisitType visitType, int year, decimal limit)
    {
        MedisaveClaim.Deduction(5000m, 5000m, visitType, true, year).ShouldBe(limit);
    }
}
