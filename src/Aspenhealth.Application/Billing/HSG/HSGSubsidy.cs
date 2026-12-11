using Aspenhealth.Application.Contract.Billing;
using Aspenhealth.Domain.Shared;

namespace Aspenhealth.Application.Billing.HSG;

public class HSGSubsidy : ISubsidyPlan
{
    private static readonly Dictionary<ChasTier, HsgSubsidyRate> SubsidyMap = new()
    {
        { ChasTier.Green, new(28m,40m,0.5m,0m) },
        { ChasTier.Orange, new(50m,80m,0.75m,0.75m) },
        { ChasTier.Blue, new(80m, 125m, 0.75m,0.75m) },
        { ChasTier.MerdekaGreen, new(85m,130m,0.8125m,0m) },
        { ChasTier.MerdekaOrangeBlue, new(85m,130m,0.8125m,0.8125m) },
        { ChasTier.PioneerGreen, new(90m,135m,0.875m,0m) },
        { ChasTier.PioneerOrangeBlue, new(90m,135m,0.875m,0.875m) },
    };

    public SubsidyResult Calculate(InvoiceDto invoice)
    {
        var subsidyRate = SubsidyMap.GetValueOrDefault(invoice.ChasTier, new HsgSubsidyRate());
        var cdmp = invoice.InvoiceLineItem
            .Where(x => x.EligibleScheme.HasFlag(SubsidyScheme.Hsg))
            .ToList();
        var acute = invoice.InvoiceLineItem
            .Where(x => x.EligibleScheme == SubsidyScheme.Chas)
            .ToList();

        decimal sdlSubTotal = cdmp
            .Where(x => x.LineType == LineTypeConsts.SDLDrug)
            .Sum(x => x.LineTotal.GetValueOrDefault());

        decimal mafSubTotal = cdmp
            .Where(x => x.LineType == LineTypeConsts.MAFDrug)
            .Sum(x => x.LineTotal.GetValueOrDefault());

        // The percentages are for CDMP drugs. Acute drugs, listed or not, share the dollar cap.
        decimal acuteSubTotal = acute.Sum(x => x.LineTotal.GetValueOrDefault());
        decimal otherSubTotal = acuteSubTotal + cdmp
            .Where(x => x.LineType != LineTypeConsts.SDLDrug && x.LineType != LineTypeConsts.MAFDrug)
            .Sum(x => x.LineTotal.GetValueOrDefault());

        decimal sdlSubsidy = NumberUtils.RoundUp(sdlSubTotal * subsidyRate.Sdl);
        decimal mafSubsidy = NumberUtils.RoundUp(mafSubTotal * subsidyRate.Maf);

        // GST is absorbed on the whole price of subsidised listed drugs, rounded once as on the MOH sample bill.
        decimal absorbedSubTotal = sdlSubTotal + (subsidyRate.Maf > 0m ? mafSubTotal : 0m);
        decimal gstAbsorbed = NumberUtils.RoundUp(absorbedSubTotal * invoice.GstRate);

        decimal otherGross = NumberUtils.RoundUp(otherSubTotal * (1 + invoice.GstRate));
        decimal visitCap = invoice.VisitType == VisitType.Complex ? subsidyRate.Complex : subsidyRate.Simple;
        decimal otherSubsidy = Math.Min(otherGross, visitCap);

        // As in the CHAS plan, the dollar subsidy goes to the acute lines first. MediSave needs that split.
        decimal acuteSubsidy = Math.Min(NumberUtils.RoundUp(acuteSubTotal * (1 + invoice.GstRate)), otherSubsidy);

        return new SubsidyResult(SubsidyScheme.Hsg, sdlSubsidy + mafSubsidy + otherSubsidy, gstAbsorbed, acuteSubsidy);
    }
}
