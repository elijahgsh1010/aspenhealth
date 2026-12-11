using Aspenhealth.Application.Contract.Billing;
using Aspenhealth.Domain.Shared;

namespace Aspenhealth.Application.Billing.HSG;

public class HSGSubsidy : ISubsidyPlan
{
    private static Dictionary<ChasTier, HsgSubsidyRate> SubsidyMap = new();
    
    private InvoiceDto _invoice;
    
    public HSGSubsidy(InvoiceDto invoice)
    {
        _invoice = invoice;
        SubsidyMap = new Dictionary<ChasTier, HsgSubsidyRate>()
        {
            { ChasTier.Green, new(28m,40m,0.5m,0m) },
            { ChasTier.Orange, new(50m,80m,0.75m,0.75m) },
            { ChasTier.Blue, new(80m, 125m, 0.75m,0.75m) },
            { ChasTier.MerdekaGreen, new(85m,130m,0.8125m,0m) },
            { ChasTier.MerdekaOrangeBlue, new(85m,130m,0.8125m,0.8125m) },
            { ChasTier.PioneerGreen, new(90m,135m,0.875m,0m) },
            { ChasTier.PioneerOrangeBlue, new(90m,135m,0.875m,0.875m) },
        };
    }

    public void Subsidize()
    {
        if (!_invoice.IsCDMP)
        { 
            _invoice.NetPayable = _invoice.Total.GetValueOrDefault();
            return;
        }

        decimal gstRate = _invoice.GstRate;
        decimal fullSubTotal = _invoice.SubTotal.GetValueOrDefault();
        decimal fullGst = NumberUtils.RoundUp(fullSubTotal * gstRate);
        decimal fullGrossTotal = fullSubTotal + fullGst;
        var subsidyRate = SubsidyMap.GetValueOrDefault((_invoice.ChasTier), new HsgSubsidyRate());

        decimal sdlSubTotal = _invoice.InvoiceLineItem
            .Where(x => x.LineType == LineTypeConsts.SDLDrug)
            .Sum(x => x.LineTotal.GetValueOrDefault());

        decimal sdlSubsidy = NumberUtils.RoundUp(sdlSubTotal * subsidyRate.Sdl);
        decimal sdlGstAbsorbed = NumberUtils.RoundUp(sdlSubTotal * gstRate);

        decimal mafSubTotal = _invoice.InvoiceLineItem
            .Where(x => x.LineType == LineTypeConsts.MAFDrug)
            .Sum(x => x.LineTotal.GetValueOrDefault());

        decimal mafSubsidy = NumberUtils.RoundUp(mafSubTotal * subsidyRate.Maf);
        decimal mafGstAbsorbed = subsidyRate.Maf > 0m
            ? NumberUtils.RoundUp(mafSubTotal * gstRate)
            : 0.00m;

        decimal otherEligibleSubTotal = _invoice.InvoiceLineItem
            .Where(x => x.LineType != LineTypeConsts.SDLDrug && x.LineType != LineTypeConsts.MAFDrug && x.EligibleScheme.HasFlag(SubsidyScheme.Hsg))
            .Sum(x => x.LineTotal.GetValueOrDefault());

        decimal otherEligibleGross = NumberUtils.RoundUp(otherEligibleSubTotal * (1 + gstRate));
        decimal visitCap = _invoice.VisitType == VisitType.Complex ? subsidyRate.Complex : subsidyRate.Simple;
        decimal otherSubsidy = Math.Min(otherEligibleGross, visitCap);

        decimal totalSubsidy = sdlSubsidy + mafSubsidy + otherSubsidy;
        decimal totalGstAbsorbed = sdlGstAbsorbed + mafGstAbsorbed;

        _invoice.Discount = totalSubsidy;
        _invoice.NetPayable = fullGrossTotal - totalSubsidy - totalGstAbsorbed;
    }
}