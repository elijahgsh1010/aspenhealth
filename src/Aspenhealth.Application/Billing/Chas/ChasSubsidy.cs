using Aspenhealth.Application.Contract.Billing;
using Aspenhealth.Domain.Shared;

namespace Aspenhealth.Application.Billing.Chas;

public class ChasSubsidy : ISubsidyPlan
{
    private static readonly Dictionary<(ChasTier, VisitType), decimal> SubsidyMap = new()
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

    public bool IsApplicable(InvoiceDto invoice) =>
        invoice.ChasTier != ChasTier.None
        && invoice.InvoiceLineItem.Any(x => x.EligibleScheme != SubsidyScheme.None);

    public SubsidyResult Calculate(InvoiceDto invoice)
    {
        var eligible = invoice.InvoiceLineItem
            .Where(x => x.EligibleScheme.HasFlag(SubsidyScheme.Chas))
            .ToList();
        
        var eligibleGross = NumberUtils.RoundUp(eligible.Sum(x => x.LineTotal.GetValueOrDefault()) * (1 + invoice.GstRate));

        var acuteSubTotal = eligible
            .Where(x => !x.EligibleScheme.HasFlag(SubsidyScheme.Hsg))
            .Sum(x => x.LineTotal.GetValueOrDefault());
        
        var acuteGross = NumberUtils.RoundUp(acuteSubTotal * (1 + invoice.GstRate));

        if (invoice.ChasTier == ChasTier.PublicAssistance)
        {
            return new SubsidyResult(SubsidyScheme.Chas, eligibleGross, 0m, acuteGross);
        }

        var acuteSubsidy = Math.Min(acuteGross, Cap(invoice.ChasTier, VisitType.Acute));

        if (invoice.VisitType == VisitType.Acute)
        {
            return new SubsidyResult(SubsidyScheme.Chas, acuteSubsidy, 0m, acuteSubsidy);
        }

        var subsidy = Math.Min(eligibleGross - acuteGross + acuteSubsidy, Cap(invoice.ChasTier, invoice.VisitType));

        return new SubsidyResult(SubsidyScheme.Chas, subsidy, 0m, acuteSubsidy);
    }

    private static decimal Cap(ChasTier tier, VisitType visitType) => SubsidyMap.GetValueOrDefault((tier, visitType), 0.00m);
}
