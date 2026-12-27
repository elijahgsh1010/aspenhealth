using System.ComponentModel.DataAnnotations;
using Aspenhealth.Application.Billing;
using Aspenhealth.Application.Billing.Chas;
using Aspenhealth.Application.Billing.HSG;
using Aspenhealth.Application.Contract.Billing;
using Aspenhealth.Application.Contract.Conditions;
using Aspenhealth.Application.Contract.Visits;
using Aspenhealth.Core.Exceptions;
using Aspenhealth.Core.Settings;
using Aspenhealth.Domain.Settings;
using Aspenhealth.Domain.Shared;
using Microsoft.Extensions.DependencyInjection;
using Shouldly;
using Xunit;
using static Aspenhealth.Application.Test.Mocks.FakeMedicalAppService;

namespace Aspenhealth.Application.Test.Billings;

public class BillingApplicationTests : IClassFixture<DbFixture>
{
    private readonly BillingAppService _billingAppService;
    private readonly DbFixture _fixture;

    public BillingApplicationTests(DbFixture dbFixture)
    {
        _fixture = dbFixture;
        _billingAppService = dbFixture.ServiceProvider.GetRequiredService<BillingAppService>();
    }

    // visit for diabetes + flu
    // Total Bill: $105.00 (Consultation $35 + Diabetes meds $50 + Flu meds $20)
    // Flu (Acute) Subsidy: Capped at $18.50 (covers part of the flu meds/consult)
    // Diabetes (Chronic) Subsidy: Covers the rest of the chronic charges up to the $80.00 Simple Chronic visit cap
    // total payable $25
    [Fact]
    public void Should_Calculate_For_Simple_Chronic_Blue_With_Acute_Visit()
    {
        // arrange
        var chronic = SubsidyScheme.Chas | SubsidyScheme.Hsg;
        var acute = SubsidyScheme.Chas;
        var invoice = new InvoiceDto
        {
            ChasTier = ChasTier.Blue,
            VisitType = VisitType.Chronic,
            IsCDMP = true,
            GstRate = 0m, // the figures above are quoted without GST
            InvoiceLineItem = new List<InvoiceLineItemDto>
            {
                new("Consultation", LineTypeConsts.Consultation, 35m, 1) { EligibleScheme = chronic },
                new("Diabetes meds", LineTypeConsts.Drugs, 50m, 1) { EligibleScheme = chronic },
                new("Flu meds", LineTypeConsts.Drugs, 20m, 1) { EligibleScheme = acute }
            }
        };
        // act
        var result = InvoiceSettlement.Apply(invoice);

        // assert
        result.Total.ShouldBe(105m);
        result.AppliedScheme.ShouldBe(SubsidyScheme.Chas);
        result.Discount.ShouldBe(80m);
        result.NetPayable.ShouldBe(25m);
    }

    [Fact]
    public async Task Should_Calculate_For_Acute_Visit()
    {
        // arrange
        var visit = new CreateVisitDto()
        {
            Age = 30,
            ChasCardTier = ChasCardTier.Orange,
            Diagnoses = new List<CreateDiagnosisDto>()
            {
                new CreateDiagnosisDto()
                {
                    ConceptId = Cold,
                    DiagnosisType = DiagnosisType.Acute,
                    Prescriptions = new List<PrescriptionDto>()
                    {
                        new PrescriptionDto()
                        {
                            DrugId = Panadol,
                            Quantity = 1
                        }
                    }
                }
                
            }
        };

        // act
        var result = await _billingAppService.Calculate(visit);

        // assert
        // (22 + 3.67) * 1.09 = 27.98, less the Orange acute cap of 10
        result.NetPayable.ShouldBe(17.98m);
    }

    [Fact]
    public async Task Should_Calculate_Simple_Chronic_Orange()
    {
        // arrange
        var visit = new CreateVisitDto()
        {
            Age = 40,
            ChasCardTier = ChasCardTier.Orange,
            IsHsg = true,
            Diagnoses = new List<CreateDiagnosisDto>()
            {
                new CreateDiagnosisDto()
                {
                    ConceptId = Hypertension,
                    DiagnosisType = DiagnosisType.Chronic,
                    Prescriptions = new List<PrescriptionDto>()
                    {
                        new PrescriptionDto()
                        {
                            DrugId = ListedTablet,
                            Quantity = 1
                        },
                        new PrescriptionDto()
                        {
                            DrugId = Pen,
                            Quantity = 1
                        }
                    }
                }
            }
        };
        
        // act
        var result = await _billingAppService.Calculate(visit);
        
        // assert
        // 22 + 10.5 + 123.20 = 155.7
        // 0 + 2.62 + 30.8 = 33.42
        result.NetPayable.ShouldBe(33.42m);
    }

    private static CreateDiagnosisDto Diagnosis(long conceptId, params long[] drugIds) => new()
    {
        ConceptId = conceptId,
        Prescriptions = drugIds.Select(id => new PrescriptionDto { DrugId = id, Quantity = 1 }).ToList()
    };

    private static CreateVisitDto Visit(ChasCardTier card, bool isHsg, params CreateDiagnosisDto[] diagnoses) => new()
    {
        Age = 40,
        ChasCardTier = card,
        IsHsg = isHsg,
        Diagnoses = diagnoses.ToList()
    };

    [Fact]
    public void Plans_Reproduce_The_Moh_Sample_Bill()
    {
        InvoiceLineItemDto Line(string type, decimal price) =>
            new(type, type, price, 1) { EligibleScheme = SubsidyScheme.Chas | SubsidyScheme.Hsg };
        var invoice = new InvoiceDto
        {
            ChasTier = ChasTier.Blue,
            VisitType = VisitType.Complex,
            GstRate = 0.09m,
            InvoiceLineItem = new List<InvoiceLineItemDto>
            {
                Line(LineTypeConsts.Consultation, 50m),
                Line(LineTypeConsts.SDLDrug, 92.70m),
                Line(LineTypeConsts.SDLDrug, 36m),
                Line(LineTypeConsts.SDLDrug, 36m),
                Line(LineTypeConsts.SDLDrug, 36m),
                Line(LineTypeConsts.Drugs, 20m)
            }
        };

        var chas = new ChasSubsidy().Calculate(invoice);
        var hsg = new HSGSubsidy().Calculate(invoice);

        (295.06m - chas.Subsidy - chas.GstAbsorbed).ShouldBe(170.06m);
        hsg.GstAbsorbed.ShouldBe(18.06m);
        (295.06m - hsg.Subsidy - hsg.GstAbsorbed).ShouldBe(50.17m);
    }

    [Fact]
    public async Task Should_Pick_Chas_When_It_Subsidises_More_Than_Hsg()
    {
        var result = await _billingAppService.Calculate( Visit(ChasCardTier.Orange, true, Diagnosis(Hypertension, ListedTablet)));

        result.AppliedScheme.ShouldBe(SubsidyScheme.Chas);
        result.NetPayable.ShouldBe(0m);
    }

    [Fact]
    public async Task Should_Subsidise_Unlisted_Drug_Of_A_Cdmp_Condition_Under_The_Hsg_Dollar_Cap()
    {
        var result = await _billingAppService.Calculate( Visit(ChasCardTier.Blue, true, Diagnosis(Hypertension, Panadol, Pen)));

        result.AppliedScheme.ShouldBe(SubsidyScheme.Hsg);
        // consultation and the unlisted drug are fully covered, the patient pays 25% of the MAF drug
        result.NetPayable.ShouldBe(30.80m);
    }

    [Fact]
    public async Task Should_Cap_The_Acute_Part_Of_A_Chronic_Chas_Claim()
    {
        var result = await _billingAppService.Calculate(Visit(ChasCardTier.Blue, false, Diagnosis(Hypertension), Diagnosis(Cold, Pen)));

        // consultation 23.98 in full, plus the acute drug capped at 18.50
        result.Discount.ShouldBe(42.48m);
        result.NetPayable.ShouldBe(115.79m);
    }

    [Fact]
    public async Task A_Chronic_Condition_Outside_Cdmp_Gets_No_Chas_Subsidy()
    {
        var result = await _billingAppService.Calculate(
            Visit(ChasCardTier.Blue, false, Diagnosis(Reflux, Panadol)));

        result.Discount.ShouldBe(0m);
        result.NetPayable.ShouldBe(27.98m);
    }

    [Fact]
    public async Task Only_The_Acute_Part_Is_Subsidised_Beside_A_Chronic_Condition_Outside_Cdmp()
    {
        var visit = Visit(ChasCardTier.Blue, false, Diagnosis(Cold), Diagnosis(Reflux, Panadol));
        visit.Age = DateTime.Today.Year - 1945; // Pioneer: the acute cap of 28.50 is above the whole bill

        var result = await _billingAppService.Calculate(visit);

        // the consultation (23.98) is covered, the reflux drug is not
        result.Discount.ShouldBe(23.98m);
        result.NetPayable.ShouldBe(4.00m);
    }

    [Fact]
    public async Task A_Cdmp_Claim_Leaves_Out_A_Chronic_Condition_Outside_Cdmp()
    {
        var result = await _billingAppService.Calculate(
            Visit(ChasCardTier.Blue, false, Diagnosis(Hypertension), Diagnosis(Reflux, Panadol)));

        result.Discount.ShouldBe(23.98m);
        result.NetPayable.ShouldBe(4.00m);
    }

    [Theory]
    [InlineData(false, false, VisitType.Chronic)]
    [InlineData(true, false, VisitType.Complex)]
    [InlineData(false, true, VisitType.Chronic)]
    public async Task Complication_Makes_The_Visit_Complex_Only_On_The_Cdmp_Diagnosis(bool onCdmp, bool onAcute, VisitType expected)
    {
        var hypertension = Diagnosis(Hypertension);
        hypertension.HasComplication = onCdmp;
        var cold = Diagnosis(Cold);
        cold.HasComplication = onAcute;

        var result = await _billingAppService.Calculate(Visit(ChasCardTier.Blue, false, hypertension, cold));

        result.VisitType.ShouldBe(expected);
    }

    [Fact]
    public async Task Two_Cdmp_Conditions_Make_The_Visit_Complex()
    {
        var result = await _billingAppService.Calculate(
            Visit(ChasCardTier.Blue, false, Diagnosis(Hypertension), Diagnosis(Diabetes)));

        result.VisitType.ShouldBe(VisitType.Complex);
    }

    [Fact]
    public async Task The_Same_Cdmp_Condition_Twice_Is_Still_One_Condition()
    {
        var result = await _billingAppService.Calculate(
            Visit(ChasCardTier.Blue, false, Diagnosis(Hypertension), Diagnosis(Hypertension)));

        result.VisitType.ShouldBe(VisitType.Chronic);
    }

    // Orange, enrolled, hypertension and flu: a $100 bill, quoted without GST.
    [Fact]
    public void Plans_Reproduce_The_Orange_Hypertension_And_Flu_Example()
    {
        InvoiceLineItemDto Line(string type, decimal price, SubsidyScheme scheme) =>
            new(type, type, price, 1) { EligibleScheme = scheme };
        var invoice = new InvoiceDto
        {
            ChasTier = ChasTier.Orange,
            VisitType = VisitType.Chronic,
            InvoiceLineItem = new List<InvoiceLineItemDto>
            {
                Line(LineTypeConsts.Consultation, 35m, SubsidyScheme.Chas | SubsidyScheme.Hsg),
                Line(LineTypeConsts.SDLDrug, 40m, SubsidyScheme.Chas | SubsidyScheme.Hsg),
                Line(LineTypeConsts.Drugs, 25m, SubsidyScheme.Chas)
            }
        };

        new ChasSubsidy().Calculate(invoice).Subsidy.ShouldBe(50m);
        new HSGSubsidy().Calculate(invoice).Subsidy.ShouldBe(80m);
    }

    [Fact]
    public async Task Hsg_Covers_An_Acute_Drug_Under_The_Dollar_Cap()
    {
        var result = await _billingAppService.Calculate(Visit(ChasCardTier.Orange, true,
            Diagnosis(Hypertension, Pen),
            Diagnosis(Cold, Panadol)));

        result.AppliedScheme.ShouldBe(SubsidyScheme.Hsg);
        // the consultation and the cold drug are covered, the patient pays 25% of the pen
        result.NetPayable.ShouldBe(30.80m);
    }

    [Fact]
    public async Task An_Acute_Listed_Drug_Gets_The_Dollar_Cap_Not_The_Hsg_Percentage()
    {
        var result = await _billingAppService.Calculate(Visit(ChasCardTier.Blue, true,
            Diagnosis(Hypertension, Pen),
            Diagnosis(Cold, ListedTablet)));

        result.AppliedScheme.ShouldBe(SubsidyScheme.Hsg);
        // 75% of the pen (92.40), plus consultation and cold drug in full (35.43)
        result.Discount.ShouldBe(127.83m);
        // GST is absorbed on the pen only
        result.GstAbsorbed.ShouldBe(11.09m);
    }

    [Fact]
    public async Task Public_Assistance_Pays_A_Whole_Acute_Visit()
    {
        var result = await _billingAppService.Calculate(Visit(ChasCardTier.PublicAssistance, false, Diagnosis(Cold, Panadol)));

        result.Discount.ShouldBe(27.98m);
        result.NetPayable.ShouldBe(0m);
    }

    [Fact]
    public async Task Public_Assistance_Does_Not_Cover_A_Chronic_Condition_Outside_Cdmp()
    {
        var result = await _billingAppService.Calculate(Visit(ChasCardTier.PublicAssistance, false,
            Diagnosis(Hypertension), Diagnosis(Reflux, Panadol)));

        // the consultation is covered, the reflux drug is not, and MediSave cannot pay it
        result.NetPayable.ShouldBe(4.00m);
        result.CashPayable.ShouldBe(4.00m);
    }

    [Theory]
    [InlineData(ChasTier.Green, 0, 28, 40, 50, 0)]
    [InlineData(ChasTier.Orange, 10, 50, 80, 75, 75)]
    [InlineData(ChasTier.Blue, 18.50, 80, 125, 75, 75)]
    [InlineData(ChasTier.MerdekaGreen, 23.50, 85, 130, 81.25, 0)]
    [InlineData(ChasTier.MerdekaOrangeBlue, 23.50, 85, 130, 81.25, 81.25)]
    [InlineData(ChasTier.PioneerGreen, 28.50, 90, 135, 87.5, 0)]
    [InlineData(ChasTier.PioneerOrangeBlue, 28.50, 90, 135, 87.5, 87.5)]
    public void Each_Card_Gets_Its_Published_Rates(ChasTier tier, decimal acute, decimal simple, decimal complex, decimal sdl, decimal maf)
    {
        InvoiceDto Bill(VisitType visitType, string lineType, decimal price) => new()
        {
            ChasTier = tier,
            VisitType = visitType,
            GstRate = 0.09m,
            InvoiceLineItem = new List<InvoiceLineItemDto>
            {
                new(lineType, lineType, price, 1)
                {
                    EligibleScheme = visitType == VisitType.Acute
                        ? SubsidyScheme.Chas
                        : SubsidyScheme.Chas | SubsidyScheme.Hsg
                }
            }
        };
        var chas = new ChasSubsidy();
        var hsg = new HSGSubsidy();

        // a bill far above every cap shows the cap itself
        chas.Calculate(Bill(VisitType.Acute, LineTypeConsts.Consultation, 1000m)).Subsidy.ShouldBe(acute);
        chas.Calculate(Bill(VisitType.Chronic, LineTypeConsts.Consultation, 1000m)).Subsidy.ShouldBe(simple);
        chas.Calculate(Bill(VisitType.Complex, LineTypeConsts.Consultation, 1000m)).Subsidy.ShouldBe(complex);
        hsg.Calculate(Bill(VisitType.Chronic, LineTypeConsts.Consultation, 1000m)).Subsidy.ShouldBe(simple);
        hsg.Calculate(Bill(VisitType.Complex, LineTypeConsts.Consultation, 1000m)).Subsidy.ShouldBe(complex);

        var sdlResult = hsg.Calculate(Bill(VisitType.Chronic, LineTypeConsts.SDLDrug, 100m));
        sdlResult.Subsidy.ShouldBe(sdl);
        sdlResult.GstAbsorbed.ShouldBe(9m);

        var mafResult = hsg.Calculate(Bill(VisitType.Chronic, LineTypeConsts.MAFDrug, 100m));
        mafResult.Subsidy.ShouldBe(maf);
        mafResult.GstAbsorbed.ShouldBe(maf > 0 ? 9m : 0m);
    }

    [Theory]
    [InlineData(1949, ChasTier.PioneerOrangeBlue)]
    [InlineData(1950, ChasTier.MerdekaOrangeBlue)]
    [InlineData(1959, ChasTier.MerdekaOrangeBlue)]
    [InlineData(1960, ChasTier.Blue)]
    public async Task The_Patient_Age_Sets_The_Generation(int birthYear, ChasTier expected)
    {
        var visit = Visit(ChasCardTier.Blue, false, Diagnosis(Cold));
        visit.Age = DateTime.Today.Year - birthYear;

        var result = await _billingAppService.Calculate(visit);

        result.ChasTier.ShouldBe(expected);
    }

    [Fact]
    public async Task Should_Use_The_Consultation_Fee_Setting()
    {
        using var scope = _fixture.ServiceProvider.CreateScope();
        var settings = scope.ServiceProvider.GetRequiredService<ISettingManager>();
        await settings.SetGlobalAsync(AspenhealthSettings.ConsultationFee, "35.50");
        try
        {
            var result = await _billingAppService.Calculate(Visit(ChasCardTier.None, false, Diagnosis(Cold)));

            result.SubTotal.ShouldBe(35.50m);
        }
        finally
        {
            await settings.SetGlobalAsync(AspenhealthSettings.ConsultationFee, null);
        }
    }

    [Fact]
    public async Task Should_Reject_Visit_Without_Diagnosis_Or_Vaccine()
    {
        var empty = Visit(ChasCardTier.Blue, false);
        var missing = Visit(ChasCardTier.Blue, false);
        missing.Diagnoses = null!;

        await Should.ThrowAsync<UserFriendlyException>(() => _billingAppService.Calculate(empty));
        await Should.ThrowAsync<UserFriendlyException>(() => _billingAppService.Calculate(missing));
    }

    [Fact]
    public async Task Should_Reject_Healthier_Sg_Enrolment_Below_Age_40()
    {
        var visit = Visit(ChasCardTier.Blue, true, Diagnosis(Cold));
        visit.Age = 39;

        var error = await Should.ThrowAsync<UserFriendlyException>(() => _billingAppService.Calculate(visit));
        error.Message.ShouldContain("age 40");
    }

    [Fact]
    public async Task Should_Allow_Healthier_Sg_Enrolment_From_Age_40()
    {
        var visit = Visit(ChasCardTier.Blue, true, Diagnosis(Cold));
        visit.Age = 40;

        var result = await _billingAppService.Calculate(visit);

        result.InvoiceLineItem.ShouldNotBeEmpty();
    }

    [Fact]
    public async Task Should_Allow_A_Visit_Below_Age_40_When_Not_Enrolled_In_Healthier_Sg()
    {
        var visit = Visit(ChasCardTier.Blue, false, Diagnosis(Cold));
        visit.Age = 39;

        var result = await _billingAppService.Calculate(visit);

        result.InvoiceLineItem.ShouldNotBeEmpty();
    }

    [Theory]
    [InlineData(39, true, false)]
    [InlineData(40, true, true)]
    [InlineData(39, false, true)]
    public void CreateVisitDto_Validates_Healthier_Sg_Against_Age(int age, bool isHsg, bool expectedValid)
    {
        var visit = new CreateVisitDto
        {
            Age = age,
            IsHsg = isHsg,
            Diagnoses = [Diagnosis(Cold)]
        };
        var results = new List<ValidationResult>();

        var valid = Validator.TryValidateObject(visit, new ValidationContext(visit), results, validateAllProperties: true);

        valid.ShouldBe(expectedValid);
    }
}