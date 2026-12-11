using Aspenhealth.Application.Billing;
using Aspenhealth.Application.Contract.Billing;
using Aspenhealth.Application.Contract.Conditions;
using Aspenhealth.Application.Contract.Visits;
using Aspenhealth.Domain.Shared;
using Microsoft.Extensions.DependencyInjection;
using Shouldly;
using Xunit;
using static Aspenhealth.Application.Test.Mocks.FakeMedicalAppService;

namespace Aspenhealth.Application.Test.Billings;

public class VaccinationTests : IClassFixture<DbFixture>
{
    private readonly BillingAppService _billingAppService;
    private readonly DbFixture _fixture;

    public VaccinationTests(DbFixture dbFixture)
    {
        _fixture = dbFixture;
        _billingAppService = dbFixture.ServiceProvider.GetRequiredService<BillingAppService>();
    }

    private static int AgeBornIn(int year) => DateTime.Today.Year - year;

    private static CreateVisitDto Visit(ChasCardTier card, bool isHsg, int age, int vaccineId, params CreateDiagnosisDto[] diagnoses) => new()
    {
        ChasCardTier = card,
        IsHsg = isHsg,
        Age = age,
        Gender = Gender.Female,
        Diagnoses = diagnoses.ToList(),
        Vaccinations = [new CreateVaccinationDto { VaccineId = vaccineId }]
    };

    private static CreateDiagnosisDto Diagnosis(long conceptId, params long[] drugIds) => new()
    {
        ConceptId = conceptId,
        Prescriptions = drugIds.Select(x => new PrescriptionDto { DrugId = x }).ToList()
    };

    private static decimal Payable(InvoiceDto invoice)
    {
        var line = invoice.InvoiceLineItem.Single(x => x.LineType == LineTypeConsts.Vaccination);
        return line.LineTotal!.Value * (1 + invoice.GstRate) - line.Discount!.Value - line.GstAbsorbed!.Value;
    }

    [Theory]
    [InlineData(ChasCardTier.None, false, 1990, 35)]
    [InlineData(ChasCardTier.Green, false, 1990, 35)]
    [InlineData(ChasCardTier.Orange, false, 1990, 18)]
    [InlineData(ChasCardTier.Blue, false, 1990, 18)]
    [InlineData(ChasCardTier.None, false, 1955, 18)] // Merdeka Generation
    [InlineData(ChasCardTier.Blue, false, 1945, 9)]  // Pioneer Generation
    [InlineData(ChasCardTier.PublicAssistance, false, 1990, 0)]
    [InlineData(ChasCardTier.None, true, 1960, 0)]   // enrolment alone makes it free
    public async Task Should_Cap_What_The_Patient_Pays_Per_Dose(ChasCardTier card, bool isHsg, int born, decimal payable)
    {
        var visit = Visit(card, isHsg, AgeBornIn(born), Flu);
        visit.Vaccinations[0].HasQualifyingCondition = true;

        var result = await _billingAppService.Calculate(visit);

        Payable(result).ShouldBe(payable);
    }

    [Fact]
    public async Task Should_Add_The_Vaccine_To_The_Visit_Bill()
    {
        // Merdeka Blue: consultation 22 + GST is 23.98, CHAS acute pays 23.50. Flu is capped at 18.
        var result = await _billingAppService.Calculate(Visit(ChasCardTier.Blue, false, AgeBornIn(1955), Flu, Diagnosis(Cold)));

        result.Total.ShouldBe(73.03m);
        result.NetPayable.ShouldBe(0.48m + 18m);
    }

    [Fact]
    public async Task Should_Bill_A_Vaccine_Only_Visit_Without_A_Consultation()
    {
        var visit = Visit(ChasCardTier.Blue, false, AgeBornIn(1955), Flu);
        visit.MedisaveBalance = 100m;

        var result = await _billingAppService.Calculate(visit);

        result.InvoiceLineItem.ShouldHaveSingleItem().LineType.ShouldBe(LineTypeConsts.Vaccination);
        result.AppliedScheme.ShouldBe(SubsidyScheme.None);
        result.NetPayable.ShouldBe(18m);
        result.MedisaveDeduction.ShouldBe(0m);
        result.CashPayable.ShouldBe(18m);
    }

    [Fact]
    public async Task Should_Use_The_Card_Cap_When_There_Is_No_Healthier_Sg_Price()
    {
        var result = await _billingAppService.Calculate(Visit(ChasCardTier.Blue, true, 62, Shingles, Diagnosis(Cold)));

        Payable(result).ShouldBe(75m);
    }

    [Theory]
    [InlineData(Flu, 64, Gender.Female, Cold, false, false)]
    [InlineData(Flu, 65, Gender.Male, Cold, false, true)]
    [InlineData(Flu, 40, Gender.Male, Diabetes, false, false)]  // a diagnosis alone does not qualify
    [InlineData(Flu, 40, Gender.Male, Cold, true, true)]        // the clinic confirming it does
    [InlineData(Flu, 17, Gender.Male, Diabetes, true, false)]
    [InlineData(Shingles, 59, Gender.Male, Diabetes, false, false)]
    [InlineData(Shingles, 45, Gender.Male, Cold, true, true)]
    [InlineData(Shingles, 60, Gender.Male, Cold, false, true)]
    [InlineData(Hpv, 17, Gender.Female, Cold, false, false)]
    [InlineData(Hpv, 18, Gender.Female, Cold, false, true)]
    [InlineData(Hpv, 26, Gender.Female, Cold, false, true)]
    [InlineData(Hpv, 27, Gender.Female, Cold, true, false)]     // nothing to confirm for this vaccine
    [InlineData(Hpv, 22, Gender.Male, Cold, false, false)]
    [InlineData(Tdap, 30, Gender.Female, Cold, false, false)]
    [InlineData(Tdap, 30, Gender.Female, Cold, true, true)]
    [InlineData(Tdap, 30, Gender.Male, Cold, true, false)]
    public async Task Should_Subsidise_Only_When_The_Schedule_Recommends_The_Dose(int vaccine, int age, Gender gender, long condition, bool confirmed, bool eligible)
    {
        var visit = Visit(ChasCardTier.Blue, false, age, vaccine, Diagnosis(condition));
        visit.Gender = gender;
        visit.Vaccinations[0].HasQualifyingCondition = confirmed;

        var result = await _billingAppService.Calculate(visit);

        var line = result.InvoiceLineItem.Single(x => x.LineType == LineTypeConsts.Vaccination);
        (line.Discount > 0m).ShouldBe(eligible);
        (line.SubsidyNote is null).ShouldBe(eligible);
    }


    [Fact]
    public async Task Should_Not_Let_A_Vaccine_Change_The_Medisave_Claim()
    {
        var visit = Visit(ChasCardTier.Blue, false, 50, Flu, Diagnosis(Diabetes, Meds180));
        visit.MedisaveBalance = 1000m;
        visit.Vaccinations[0].HasQualifyingCondition = true;
        var withVaccine = await _billingAppService.Calculate(visit);

        visit.Vaccinations = [];
        var without = await _billingAppService.Calculate(visit);

        without.MedisaveDeduction!.Value.ShouldBeGreaterThan(0m);
        withVaccine.MedisaveDeduction.ShouldBe(without.MedisaveDeduction);
        withVaccine.CashPayable.ShouldBe(without.CashPayable + 18m);
    }
}
