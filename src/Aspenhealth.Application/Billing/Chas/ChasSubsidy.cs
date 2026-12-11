using Aspenhealth.Application.Contract.Billing;
using Aspenhealth.Domain.Shared;

namespace Aspenhealth.Application.Billing.Chas;

public class ChasSubsidy : ISubsidyPlan
{
    private static Dictionary<(ChasTier, VisitType), decimal> SubsidyMap = new();
    
    private InvoiceDto _invoice;
    public ChasSubsidy(InvoiceDto invoice)
    {
       _invoice = invoice; 
       SubsidyMap = new()
       {
           { (ChasTier.Green, VisitType.Acute), 0.00m },
           { (ChasTier.Orange, VisitType.Acute), 10.00m },
           { (ChasTier.Blue, VisitType.Acute), 18.50m },
           { (ChasTier.MerdekaGreen, VisitType.Acute), 23.50m },
           { (ChasTier.MerdekaOrangeBlue, VisitType.Acute), 23.50m },
           { (ChasTier.PioneerGreen, VisitType.Acute), 28.50m },
           { (ChasTier.PioneerOrangeBlue, VisitType.Acute), 28.50m },

           { (ChasTier.Green, VisitType.Chronic), 28.00m },
           { (ChasTier.Orange, VisitType.Chronic), 50.00m },
           { (ChasTier.Blue, VisitType.Chronic), 80.00m },
           { (ChasTier.MerdekaGreen, VisitType.Chronic), 85.00m },
           { (ChasTier.MerdekaOrangeBlue, VisitType.Chronic), 85.00m },
           { (ChasTier.PioneerGreen, VisitType.Chronic), 90.00m },
           { (ChasTier.PioneerOrangeBlue, VisitType.Chronic), 90.00m },

           { (ChasTier.Green, VisitType.Complex), 40.00m },
           { (ChasTier.Orange, VisitType.Complex), 80.00m },
           { (ChasTier.Blue, VisitType.Complex), 125.00m },
           { (ChasTier.MerdekaGreen, VisitType.Complex), 130.00m },
           { (ChasTier.MerdekaOrangeBlue, VisitType.Complex), 130.00m },
           { (ChasTier.PioneerGreen, VisitType.Complex), 135.00m },
           { (ChasTier.PioneerOrangeBlue, VisitType.Complex), 135.00m }
       };
    }


    public async Task Subsidize()
    {
        if (!_invoice.IsCDMP || _invoice.VisitType != VisitType.Acute)
        { 
            _invoice.NetPayable = _invoice.Total.GetValueOrDefault();
            return;
        }
        
        var subsidizeAmt = SubsidyMap.GetValueOrDefault((_invoice.ChasTier, _invoice.VisitType), 0.00m);
        
        decimal eligibleSubtotal = _invoice.InvoiceLineItem.Sum(x => x.LineTotal ?? 0.00m);

        decimal totalBeforeGst = _invoice.SubTotal.GetValueOrDefault();

        decimal gstAmount = Math.Round(totalBeforeGst * _invoice.GstRate, 2, MidpointRounding.AwayFromZero);
        decimal grossTotalWithGst = totalBeforeGst + gstAmount;

        decimal eligibleGross = Math.Round(eligibleSubtotal * (1 + _invoice.GstRate), 2, MidpointRounding.AwayFromZero);
        decimal subsidizeAmtToApply = Math.Min(eligibleGross, subsidizeAmt);

        decimal netPayable = grossTotalWithGst - subsidizeAmtToApply;

        _invoice.Discount = subsidizeAmtToApply;
        _invoice.NetPayable = netPayable;
    }
    
    
    
}