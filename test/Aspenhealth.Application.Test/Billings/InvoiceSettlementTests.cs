using Aspenhealth.Application.Billing;
using Aspenhealth.Application.Billing.Chas;
using Aspenhealth.Application.Billing.HSG;
using Aspenhealth.Application.Contract.Billing;
using Aspenhealth.Application.Contract.Conditions;
using Aspenhealth.Domain.Shared;
using Shouldly;
using Xunit;

namespace Aspenhealth.Application.Test.Billings;

public class InvoiceSettlementTests
{
    private static readonly VaccinationDto Flu = new()
    {
        Id = 1,
        Name = "Flu",
        ClinicCharge = 45m,
        HsgCap = 0m,
        PioneerCap = 9m,
        MerdekaBlueOrangeCap = 18m,
        GreenNonChasCap = 35m,
        FromAge = 65,
        NeedsConfirmation = true,
        EligibilityNote = "65 and older, or a qualifying condition"
    };

    private static InvoiceLineItemDto Line(string type, decimal price, SubsidyScheme scheme) =>
        new(type, type, price, 1) { EligibleScheme = scheme };

    private static InvoiceDto Draft(
        ChasTier tier,
        VisitType visitType,
        bool isHsg,
        bool isCdmp,
        params InvoiceLineItemDto[] lines) => new()
    {
        ChasTier = tier,
        VisitType = visitType,
        IsHSG = isHsg,
        IsCDMP = isCdmp,
        GstRate = 0.09m,
        InvoiceLineItem = lines.ToList()
    };

    private static readonly VaccinationDto CheapFlu = new()
    {
        Id = 1,
        Name = "Flu",
        ClinicCharge = 10.50m,
        HsgCap = 0m,
        PioneerCap = 9m,
        MerdekaBlueOrangeCap = 18m,
        GreenNonChasCap = 35m,
        FromAge = 65,
        NeedsConfirmation = true,
        EligibilityNote = "65 and older, or a qualifying condition"
    };

    private static VaccinationCharge Charge(InvoiceLineItemDto line, int age, bool confirmed) =>
        new(line, Flu, age, Gender.Female, confirmed);

    private static InvoiceLineItemDto VaccineLine() =>
        new("1", LineTypeConsts.Vaccination, 10.50m, 1) { Description = "Flu" };

    [Fact]
    public void Settles_An_Eligible_Vaccine_Together_With_The_Visit_Subsidy()
    {
        var consult = Line(LineTypeConsts.Consultation, 22m, SubsidyScheme.Chas);
        var vaccine = new InvoiceLineItemDto("1", LineTypeConsts.Vaccination, 45m, 1) { Description = "Flu" };
        var invoice = Draft(ChasTier.Blue, VisitType.Acute, isHsg: false, isCdmp: false, consult, vaccine);

        var result = InvoiceSettlement.Apply(invoice, [Charge(vaccine, age: 70, confirmed: false)]);

        vaccine.Discount.ShouldBe(27.00m);
        vaccine.GstAbsorbed.ShouldBe(4.05m);
        vaccine.SubsidyNote.ShouldBeNull();
        result.AppliedScheme.ShouldBe(SubsidyScheme.Chas);
        result.Total.ShouldBe(73.03m);
        result.Discount.ShouldBe(45.50m); // flu 27.00 + CHAS acute cap 18.50
        result.GstAbsorbed.ShouldBe(4.05m);
        result.NetPayable.ShouldBe(23.48m); // flu cap 18 + remaining consult 5.48
        result.CashPayable.ShouldBe(23.48m);
    }

    [Fact]
    public void Leaves_An_Ineligible_Vaccine_Unsubsidised_While_The_Visit_Is_Still_Settled()
    {
        var consult = Line(LineTypeConsts.Consultation, 22m, SubsidyScheme.Chas);
        var vaccine = new InvoiceLineItemDto("1", LineTypeConsts.Vaccination, 45m, 1) { Description = "Flu" };
        var invoice = Draft(ChasTier.Blue, VisitType.Acute, isHsg: false, isCdmp: false, consult, vaccine);

        var result = InvoiceSettlement.Apply(invoice, [Charge(vaccine, age: 40, confirmed: false)]);

        vaccine.Discount.ShouldBe(0m);
        vaccine.GstAbsorbed.ShouldBe(0m);
        vaccine.SubsidyNote.ShouldNotBeNull();
        result.AppliedScheme.ShouldBe(SubsidyScheme.Chas);
        result.Discount.ShouldBe(18.50m);
        result.GstAbsorbed.ShouldBe(0m);
        // consult remainder 5.48 + full flu 49.05
        result.NetPayable.ShouldBe(54.53m);
    }

    [Fact]
    public void Floors_NetPayable_At_Zero_When_Public_Assistance_Multi_Line_Gst_Rounding_Would_Go_Negative()
    {
        // Each 10.50 slice rounds to 11.45 with GST; two slices sum to 22.90, while the invoice total is 22.89.
        var first = new InvoiceLineItemDto("1", LineTypeConsts.Vaccination, 10.50m, 1) { Description = "Flu" };
        var second = new InvoiceLineItemDto("1", LineTypeConsts.Vaccination, 10.50m, 1) { Description = "Flu" };
        var invoice = Draft(ChasTier.PublicAssistance, VisitType.Acute, isHsg: false, isCdmp: false, first, second);
        var result = InvoiceSettlement.Apply(invoice,
        [
            new VaccinationCharge(first, CheapFlu, 70, Gender.Female, true),
            new VaccinationCharge(second, CheapFlu, 70, Gender.Female, true)
        ]);

        result.Total.ShouldBe(22.89m);
        (result.Discount + result.GstAbsorbed).ShouldBe(22.90m);
        result.NetPayable.ShouldBe(0m);
        result.CashPayable.ShouldBe(0m);
    }

    [Fact]
    public void Public_Assistance_Pays_A_Multi_Line_Visit_In_Full()
    {
        var invoice = Draft(ChasTier.PublicAssistance, VisitType.Acute, isHsg: false, isCdmp: false,
            Line(LineTypeConsts.Consultation, 22m, SubsidyScheme.Chas),
            Line(LineTypeConsts.Drugs, 3.67m, SubsidyScheme.Chas),
            Line(LineTypeConsts.Drugs, 10.50m, SubsidyScheme.Chas));

        var result = InvoiceSettlement.Apply(invoice);

        result.AppliedScheme.ShouldBe(SubsidyScheme.Chas);
        result.NetPayable.ShouldBe(0m);
        result.CashPayable.ShouldBe(0m);
    }

    [Theory]
    [InlineData(ChasTier.None, false, false, true, false, false)]
    [InlineData(ChasTier.Blue, false, false, true, true, false)]
    [InlineData(ChasTier.Blue, true, false, true, true, false)]
    [InlineData(ChasTier.Blue, true, true, true, true, true)]
    [InlineData(ChasTier.Blue, true, true, false, false, false)]
    public void Plans_Report_When_They_Apply(
        ChasTier tier, bool isHsg, bool isCdmp, bool hasEligibleLine, bool chasApplies, bool hsgApplies)
    {
        var scheme = hasEligibleLine
            ? (isCdmp ? SubsidyScheme.Chas | SubsidyScheme.Hsg : SubsidyScheme.Chas)
            : SubsidyScheme.None;
        var invoice = Draft(tier, isCdmp ? VisitType.Chronic : VisitType.Acute, isHsg, isCdmp,
            Line(LineTypeConsts.Consultation, 22m, scheme));

        new ChasSubsidy().IsApplicable(invoice).ShouldBe(chasApplies);
        new HSGSubsidy().IsApplicable(invoice).ShouldBe(hsgApplies);
    }

    [Fact]
    public void Picks_The_Plan_With_The_Larger_Benefit()
    {
        var orangeHsg = Draft(ChasTier.Orange, VisitType.Chronic, isHsg: true, isCdmp: true,
            Line(LineTypeConsts.Consultation, 22m, SubsidyScheme.Chas | SubsidyScheme.Hsg),
            Line(LineTypeConsts.SDLDrug, 10.50m, SubsidyScheme.Chas | SubsidyScheme.Hsg));

        var result = InvoiceSettlement.Apply(orangeHsg);

        var chas = new ChasSubsidy().Calculate(orangeHsg);
        var hsg = new HSGSubsidy().Calculate(orangeHsg);
        result.AppliedScheme.ShouldBe(chas.Benefit >= hsg.Benefit ? SubsidyScheme.Chas : SubsidyScheme.Hsg);
        result.AppliedScheme.ShouldBe(SubsidyScheme.Chas);
    }

    [Fact]
    public void Picks_Hsg_When_It_Subsidises_More_Than_Chas()
    {
        var invoice = Draft(ChasTier.Blue, VisitType.Chronic, isHsg: true, isCdmp: true,
            Line(LineTypeConsts.Consultation, 22m, SubsidyScheme.Chas | SubsidyScheme.Hsg),
            Line(LineTypeConsts.Drugs, 3.67m, SubsidyScheme.Chas | SubsidyScheme.Hsg),
            Line(LineTypeConsts.MAFDrug, 123.20m, SubsidyScheme.Chas | SubsidyScheme.Hsg));

        var result = InvoiceSettlement.Apply(invoice);

        result.AppliedScheme.ShouldBe(SubsidyScheme.Hsg);
        result.NetPayable.ShouldBe(30.80m);
    }

    [Fact]
    public void Chronic_Visit_With_Medisave_Does_Not_Claim_A_Phantom_Cent_When_Vaccine_Gst_Rounding_Floors_NetPayable()
    {
        // Public Assistance, diabetes, two $10.50 flu shots: GST slices sum to 0.01 more than the invoice total.
        var consult = Line(LineTypeConsts.Consultation, 22m, SubsidyScheme.Chas | SubsidyScheme.Hsg);
        var first = VaccineLine();
        var second = VaccineLine();
        var invoice = Draft(ChasTier.PublicAssistance, VisitType.Chronic, isHsg: false, isCdmp: true, consult, first, second);

        var result = InvoiceSettlement.Apply(invoice,
        [
            new VaccinationCharge(first, CheapFlu, 30, Gender.Female, true),
            new VaccinationCharge(second, CheapFlu, 30, Gender.Female, true)
        ], medisaveBalance: 20m);

        result.SubTotal.ShouldBe(43.00m);
        result.Total.ShouldBe(46.87m);
        result.Discount.ShouldBe(44.98m);
        result.GstAbsorbed.ShouldBe(1.90m);
        result.NetPayable.ShouldBe(0m);
        result.MedisaveDeduction.ShouldBe(0m);
        result.CashPayable.ShouldBe(0m);
    }

    [Fact]
    public void Medisave_Deduction_Does_Not_Exceed_A_Positive_NetPayable_After_Vaccine_Gst_Rounding()
    {
        // HSG covers the chronic remainder with no cash co-payment. Vaccine GST slices still over-subsidise by 0.01,
        // so MediSave must follow the floored NetPayable rather than the unrounded CDMP remainder.
        var consult = Line(LineTypeConsts.Consultation, 22m, SubsidyScheme.Chas | SubsidyScheme.Hsg);
        var pen = Line(LineTypeConsts.MAFDrug, 123.20m, SubsidyScheme.Chas | SubsidyScheme.Hsg);
        var first = VaccineLine();
        var second = VaccineLine();
        var invoice = Draft(ChasTier.Blue, VisitType.Chronic, isHsg: true, isCdmp: true, consult, pen, first, second);

        var result = InvoiceSettlement.Apply(invoice,
        [
            new VaccinationCharge(first, CheapFlu, 30, Gender.Female, true),
            new VaccinationCharge(second, CheapFlu, 30, Gender.Female, true)
        ], medisaveBalance: 1000m);

        result.NetPayable.ShouldBe(30.79m);
        result.MedisaveDeduction.ShouldBe(30.79m);
        result.CashPayable.ShouldBe(0m);
        result.MedisaveDeduction!.Value.ShouldBeLessThanOrEqualTo(result.NetPayable!.Value);
        result.CashPayable!.Value.ShouldBeGreaterThanOrEqualTo(0m);
    }
}
