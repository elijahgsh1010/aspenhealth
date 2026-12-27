using Aspenhealth.Application.Billing.Chas;
using Aspenhealth.Application.Billing.HSG;
using Aspenhealth.Application.Contract.Billing;
using Aspenhealth.Domain.Shared;

namespace Aspenhealth.Application.Billing;

/// <summary>
/// Settles a draft invoice: vaccination line subsidies, visit-level CHAS/HSG, totals, then MediSave.
/// </summary>
public static class InvoiceSettlement
{
    private static readonly ISubsidyPlan[] Plans =
    [
        new ChasSubsidy(),
        new HSGSubsidy()
    ];

    public static InvoiceDto Apply(
        InvoiceDto invoice,
        IReadOnlyList<VaccinationCharge>? vaccinations = null,
        decimal medisaveBalance = 0m)
    {
        ApplyVaccinationSubsidies(invoice, vaccinations);
        var applied = ApplyBestPlan(invoice);
        ApplyTotals(invoice, applied);
        ApplyMedisave(invoice, applied, medisaveBalance);
        return invoice;
    }

    private static void ApplyVaccinationSubsidies(InvoiceDto invoice, IReadOnlyList<VaccinationCharge>? vaccinations)
    {
        if (vaccinations is null) return;

        foreach (var charge in vaccinations)
        {
            var ineligibleReason = VaccinationSubsidy.IneligibleReason(
                charge.Vaccine, charge.Age, charge.Gender, charge.HasQualifyingCondition);
            var (subsidy, gstAbsorbed) = ineligibleReason is null
                ? VaccinationSubsidy.For(charge.Vaccine, invoice.ChasTier, invoice.IsHSG, invoice.GstRate)
                : (0m, 0m);

            charge.Line.Discount = subsidy;
            charge.Line.GstAbsorbed = gstAbsorbed;
            charge.Line.SubsidyNote = ineligibleReason;
        }
    }

    private static SubsidyResult ApplyBestPlan(InvoiceDto invoice)
    {
        return Plans
            .Where(plan => plan.IsApplicable(invoice))
            .Select(plan => plan.Calculate(invoice))
            .MaxBy(result => result.Benefit) ?? SubsidyResult.None;
    }

    private static void ApplyTotals(InvoiceDto invoice, SubsidyResult best)
    {
        var subTotal = invoice.SubTotal.GetValueOrDefault();
        var total = NumberUtils.RoundUp(subTotal * (1 + invoice.GstRate));

        invoice.Total = total;
        invoice.Tax = total - subTotal;
        invoice.AppliedScheme = best.Scheme;
        invoice.Discount = best.Subsidy + invoice.InvoiceLineItem.Sum(x => x.Discount.GetValueOrDefault());
        invoice.GstAbsorbed = best.GstAbsorbed + invoice.InvoiceLineItem.Sum(x => x.GstAbsorbed.GetValueOrDefault());
        // Independent GST slices can round a fully subsidised bill to -0.01; the patient never owes a negative amount.
        invoice.NetPayable = Math.Max(0m, total - invoice.Discount.GetValueOrDefault() - invoice.GstAbsorbed.GetValueOrDefault());
    }

    private static void ApplyMedisave(InvoiceDto invoice, SubsidyResult applied, decimal balance)
    {
        var nonCdmp = invoice.InvoiceLineItem
            .Where(x => !x.EligibleScheme.HasFlag(SubsidyScheme.Hsg))
            .ToList();
        var nonCdmpSubTotal = nonCdmp.Sum(x => x.LineTotal.GetValueOrDefault());
        var lineBenefit = nonCdmp.Sum(x => x.Discount.GetValueOrDefault() + x.GstAbsorbed.GetValueOrDefault());
        // Half-cent vaccine GST slices can make the non-CDMP remainder -0.01; treat that as fully paid.
        var nonCdmpPayable = Math.Max(0m,
            NumberUtils.RoundUp(nonCdmpSubTotal * (1 + invoice.GstRate)) - applied.NonCdmpSubsidy - lineBenefit);
        var netPayable = Math.Max(0m, invoice.NetPayable.GetValueOrDefault());
        var cdmpPayable = Math.Clamp(netPayable - nonCdmpPayable, 0m, netPayable);

        var deduction = MedisaveClaim.Deduction(cdmpPayable, balance, invoice.VisitType, invoice.IsHSG, DateTime.Today.Year);
        deduction = Math.Clamp(deduction, 0m, netPayable);

        invoice.MedisaveDeduction = deduction;
        invoice.CashPayable = netPayable - deduction;
    }
}
