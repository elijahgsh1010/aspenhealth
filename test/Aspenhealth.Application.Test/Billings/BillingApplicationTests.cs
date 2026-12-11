using Aspenhealth.Application.Billing;
using Aspenhealth.Application.Contract.Conditions;
using Aspenhealth.Application.Contract.Visits;
using Aspenhealth.Domain.Shared;
using Microsoft.Extensions.DependencyInjection;
using Shouldly;
using Xunit;

namespace Aspenhealth.Application.Test.Billings;

public class BillingApplicationTests : IClassFixture<DbFixture>
{
    private readonly BillingAppService _billingAppService;
    public static long ColdId = 82272006;
    public static long PanadolId = 225;
    public static decimal PanadolPrice = 3.67m;
    public static long HypertensionId = 59621000;
    public static long HydrochlorideTabletId = 11;
    public static decimal HydrochlorideTabletPrice = 10.50m;
    public static long PenId = 66;
    public static decimal PenPrice = 123.20m;
    
    public BillingApplicationTests(DbFixture dbFixture)
    {
        _billingAppService = dbFixture.ServiceProvider.GetRequiredService<BillingAppService>();
    }

    // visit for diabetes + flu
    // Total Bill: $105.00 (Consultation $35 + Diabetes meds $50 + Flu meds $20)
    // Flu (Acute) Subsidy: Capped at $18.50 (covers part of the flu meds/consult)
    // Diabetes (Chronic) Subsidy: Covers the rest of the chronic charges up to the $80.00 Simple Chronic visit cap
    // total payable $25
    public async Task Should_Calculate_For_Simple_Chronic_Blue_With_Acute_Visit()
    {
        // arrange
        
        // act
        
        // assert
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
                    ConceptId = ColdId,
                    DiagnosisType = DiagnosisType.Acute,
                    Prescriptions = new List<PrescriptionDto>()
                    {
                        new PrescriptionDto()
                        {
                            DrugId = PanadolId,
                            Quantity = 1
                        }
                    }
                }
                
            }
        };

        // act
        var result = await _billingAppService.Calculate(visit);

        // assert
        var totalPrice = 22 + PanadolPrice;
        var payable = totalPrice - 10;
        result.NetPayable.ShouldBe(payable);
    }

    [Fact]
    public async Task Should_Calculate_Simple_Chronic_Orange()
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
                    ConceptId = HypertensionId,
                    DiagnosisType = DiagnosisType.Chronic,
                    Prescriptions = new List<PrescriptionDto>()
                    {
                        new PrescriptionDto()
                        {
                            DrugId = HydrochlorideTabletId,
                            Quantity = 1
                        },
                        new PrescriptionDto()
                        {
                            DrugId = PenId,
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
        // 0 + 2.62 + 30.8 = 
        result.NetPayable.ShouldBe(33.42m);
    }

    [Fact]
    public async Task Test()
    {
        // act
        var invoiceDto = await _billingAppService.CalculateTest(new CreateVisitDto());

        // assert
        invoiceDto.Total.ShouldBe(34);
        invoiceDto.NetPayable.ShouldBe(0);
    }
    
}