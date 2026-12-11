using Aspenhealth.Application.Billing.Chas;
using Aspenhealth.Application.Billing.HSG;
using Aspenhealth.Application.Contract;
using Aspenhealth.Application.Contract.Billing;
using Aspenhealth.Application.Contract.Visits;
using Aspenhealth.Application.Medical;
using Aspenhealth.Domain.Shared;

namespace Aspenhealth.Application.Billing;

public class BillingAppService : ITransientDependency
{
    // by right appservice should not be injected into another app service.
    private readonly MedicalAppService _medicalAppService;
    
    public BillingAppService(MedicalAppService medicalAppService)
    {
        _medicalAppService = medicalAppService;
    }

    public virtual async Task<InvoiceDto> Calculate(CreateVisitDto input)
    {
        var invoice = await GenerateInvoice(input);
        
        var o = new HSGSubsidy(invoice);
        
        o.Subsidize();

        return invoice;
    }

    public virtual async Task<InvoiceDto> GenerateInvoice(CreateVisitDto input)
    {
        var invoice = new InvoiceDto();
        invoice.ChasCardTier = input.ChasCardTier;
        invoice.ChasTier = input.ChasCardTier.ToChasTier();

        var conceptIds = input.Diagnoses.Select(x => x.ConceptId);
        var drugIds = input.Diagnoses.SelectMany(x => x.Prescriptions).Select(x => x.DrugId);

        var filteredCondition = (await _medicalAppService.GetAllMedicalCondition())
            .Where(x => conceptIds.Contains(x.ConceptId))
            .GroupBy(x => x.Type)
            .ToDictionary(x => x.Key, x => x.ToList());
        
        var drugDictionary = (await _medicalAppService.GetAllDrugs())
            .Where(x => drugIds.Contains(x.Id))
            .ToDictionary(x => x.Id, x => x);

        foreach (var kvp in drugDictionary)
        {
            var lineItem = new InvoiceLineItemDto()
            {
                Code = kvp.Value.Id.ToString(),
                Description = kvp.Value.Medication,
                Price = kvp.Value.UnitPrice,
                Quantity = kvp.Value.Quantity,
                LineType = LineTypeConsts.Drugs
            };
            
            if (kvp.Value.Subsidy == LineTypeConsts.SDLDrug || kvp.Value.Subsidy == LineTypeConsts.MAFDrug)
            {
               lineItem.EligibleScheme = SubsidyScheme.Hsg;
               lineItem.LineType = kvp.Value.Subsidy;
            }

            invoice.InvoiceLineItem.Add(lineItem);
        }

        if (filteredCondition.TryGetValue("Chronic", out var conditions) && conditions != null && conditions.Count > 0)
        {
            invoice.VisitType = VisitType.Chronic;
            if (conditions.Any(x => x.IsCDMP))
            {
                invoice.IsCDMP = true;
                invoice.InvoiceLineItem.Add(new InvoiceLineItemDto("Consultation", LineTypeConsts.Drugs, 22, 1)
                {
                    EligibleScheme =  SubsidyScheme.Chas | SubsidyScheme.Hsg
                });
            }
        }
        else
        {
            invoice.InvoiceLineItem.Add(new InvoiceLineItemDto("Consultation", "Consultation", 22, 1)
            {
                EligibleScheme =  SubsidyScheme.Chas
            });
        }
        
        return invoice;
    }
    
    public virtual async Task<InvoiceDto> CalculateTest(CreateVisitDto input)
    {
        var invoice = await GenerateTestInvoice();
        
        var o = new ChasSubsidy(invoice);
        
        o.Subsidize();

        return invoice;
    }
    
    public virtual async Task<InvoiceDto> GenerateTestInvoice()
    {
        return new InvoiceDto()
        {
            InvoiceLineItem = new List<InvoiceLineItemDto>()
            {
                new InvoiceLineItemDto()
                {
                    Code = "Consultation",
                    Description = "Consultation",
                    Price = 22m,
                    Quantity = 1,
                    EligibleScheme = SubsidyScheme.Chas | SubsidyScheme.Hsg
                },
                new InvoiceLineItemDto()
                {
                    Code = "Ice",
                    Description = "blood pressure",
                    Price = 12m,
                    Quantity = 1,
                    EligibleScheme = SubsidyScheme.Chas | SubsidyScheme.Hsg
                }
            },
            Total = 34,
            ChasTier = ChasTier.Orange,
            VisitType =  VisitType.Chronic,
            NetPayable = 32
        };
    }
}