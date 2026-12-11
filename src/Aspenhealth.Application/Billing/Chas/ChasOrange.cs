using Aspenhealth.Application.Contract.Billing;
using Aspenhealth.Domain.Conditions;
using Aspenhealth.Domain.Shared;

namespace Aspenhealth.Application.Billing.Chas;

public class ChasOrange
{
    public const decimal AcuteVisitCap = 10m;
    public const decimal ChronicVisitCap = 50m;
    public const decimal ComplexChronicVisitCap = 80m;
    
    private InvoiceDto _invoice;
    public ChasOrange(InvoiceDto invoice)
    {
        _invoice = invoice;
    }

    public void Subsidize()
    {
        var subsidy = GetSubsidy();
        
        decimal appliedSubsidy = Math.Min(_invoice.SubTotal.GetValueOrDefault(), subsidy);
        decimal nonEligibleSubtotal = 0;
        
        decimal subsidizedEligibleSubtotal = _invoice.SubTotal.GetValueOrDefault() - appliedSubsidy;
        decimal totalBeforeGst = subsidizedEligibleSubtotal + nonEligibleSubtotal;

        // 5. Calculate GST and final payable
        decimal gstAmount = Math.Round(totalBeforeGst * _invoice.GstRate, 2, MidpointRounding.AwayFromZero);
        decimal netPayable = totalBeforeGst + gstAmount;

        _invoice.Discount = appliedSubsidy;
        _invoice.NetPayable = netPayable;

    }

    public decimal GetSubsidy()
    {
        return _invoice.VisitType switch
        {
            VisitType.Acute => AcuteVisitCap,
            VisitType.Chronic => ChronicVisitCap,
            _ => ComplexChronicVisitCap
        };
    }
    
}