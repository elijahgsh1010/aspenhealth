using System.Globalization;
using Aspenhealth.Application.Billing.Chas;
using Aspenhealth.Application.Billing.HSG;
using Aspenhealth.Application.Contract;
using Aspenhealth.Application.Contract.Billing;
using Aspenhealth.Application.Contract.Conditions;
using Aspenhealth.Application.Contract.Visits;
using Aspenhealth.Application.Medical;
using Aspenhealth.Core.Exceptions;
using Aspenhealth.Core.Settings;
using Aspenhealth.Domain.Settings;
using Aspenhealth.Domain.Shared;

namespace Aspenhealth.Application.Billing;

public class BillingAppService : ITransientDependency
{
    // by right appservice should not be injected into another app service.
    private readonly MedicalAppService _medicalAppService;
    private readonly ISettingProvider _settingProvider;

    public BillingAppService(MedicalAppService medicalAppService, ISettingProvider settingProvider)
    {
        _medicalAppService = medicalAppService;
        _settingProvider = settingProvider;
    }

    public virtual async Task<InvoiceDto> Calculate(CreateVisitDto input)
    {
        var invoice = await GenerateInvoice(input);
        var plans = new List<ISubsidyPlan>();

        if (invoice.ChasTier != ChasTier.None && invoice.InvoiceLineItem.Any(x => x.EligibleScheme != SubsidyScheme.None))
        {
            plans.Add(new ChasSubsidy());

            if (invoice.IsHSG && invoice.IsCDMP)
            {
                plans.Add(new HSGSubsidy());
            }
        }

        var applied = ApplyBestPlan(invoice, plans);
        ApplyMedisave(invoice, applied, input.MedisaveBalance);

        return invoice;
    }

    public virtual async Task<InvoiceDto> GenerateInvoice(CreateVisitDto input)
    {
        if (input.Diagnoses is not { Count: > 0 } && input.Vaccinations is not { Count: > 0 })
        {
            throw new UserFriendlyException("Add at least one diagnosis or vaccination.");
        }

        if (input.Vaccinations is { Count: > 0 } && input.Gender is null)
        {
            throw new UserFriendlyException("The patient's gender is required for a vaccination.");
        }

        var birthYear = DateTime.Today.Year - input.Age.Value;

        var invoice = new InvoiceDto();
        invoice.ChasCardTier = input.ChasCardTier;
        invoice.ChasTier = input.ChasCardTier.ToChasTier(birthYear);
        invoice.IsHSG = input.IsHsg;
        invoice.GstRate = decimal.Parse(await _settingProvider.GetOrNullAsync(AspenhealthSettings.GstRate));

        var conditions = (await _medicalAppService.GetAllMedicalCondition()).ToDictionary(x => x.ConceptId);
        var drugs = (await _medicalAppService.GetAllDrugs()).ToDictionary(x => (long)x.Id);

        var cdmpDiagnoses = input.Diagnoses.Where(x => conditions[x.ConceptId].IsCDMP).ToList();
        var cdmpConditionCount = cdmpDiagnoses.Select(x => x.ConceptId).Distinct().Count();

        invoice.IsCDMP = cdmpConditionCount > 0;
        invoice.VisitType = cdmpConditionCount switch
        {
            0 => VisitType.Acute,
            1 when !cdmpDiagnoses.Any(x => x.HasComplication) => VisitType.Chronic,
            _ => VisitType.Complex
        };

        var consultationFee = decimal.Parse(await _settingProvider.GetOrNullAsync(AspenhealthSettings.ConsultationFee));
        
        if (input.Diagnoses.Count > 0)
        {
            invoice.InvoiceLineItem.Add(new InvoiceLineItemDto(LineTypeConsts.Consultation, LineTypeConsts.Consultation, consultationFee, 1)
            {
                EligibleScheme = input.Diagnoses.Aggregate(SubsidyScheme.None, (scheme, x) => scheme | EligibleSchemeFor(conditions[x.ConceptId]))
            });
        }

        foreach (var diagnosis in input.Diagnoses)
        {
            var eligibleScheme = EligibleSchemeFor(conditions[diagnosis.ConceptId]);

            foreach (var prescription in diagnosis.Prescriptions)
            {
                var drug = drugs[prescription.DrugId];
                var isListed = drug.Subsidy == LineTypeConsts.SDLDrug || drug.Subsidy == LineTypeConsts.MAFDrug;

                invoice.InvoiceLineItem.Add(new InvoiceLineItemDto()
                {
                    Code = drug.Id.ToString(),
                    Description = drug.Medication,
                    Price = drug.UnitPrice,
                    Quantity = drug.Quantity,
                    LineType = isListed ? drug.Subsidy : LineTypeConsts.Drugs,
                    EligibleScheme = eligibleScheme
                });
            }
        }

        var vaccines = (await _medicalAppService.GetAllVaccinations()).ToDictionary(x => x.Id);

        foreach (var vaccination in input.Vaccinations)
        {
            var vaccine = vaccines[vaccination.VaccineId];
            var ineligibleReason = VaccinationSubsidy.IneligibleReason(vaccine, input.Age.Value, input.Gender, vaccination.HasQualifyingCondition);
            var (subsidy, gstAbsorbed) = ineligibleReason is null
                ? VaccinationSubsidy.For(vaccine, invoice.ChasTier, invoice.IsHSG, invoice.GstRate)
                : (0m, 0m);

            invoice.InvoiceLineItem.Add(new InvoiceLineItemDto(vaccine.Id.ToString(), LineTypeConsts.Vaccination, vaccine.ClinicCharge, 1)
            {
                Description = vaccine.Name,
                Discount = subsidy,
                GstAbsorbed = gstAbsorbed,
                SubsidyNote = ineligibleReason
            });
        }

        return invoice;
    }

    private static SubsidyScheme EligibleSchemeFor(MedicalConditionDto condition)
    {
        if (condition.IsCDMP) return SubsidyScheme.Chas | SubsidyScheme.Hsg;

        return condition.Type.Equals("Acute", StringComparison.OrdinalIgnoreCase) ? SubsidyScheme.Chas : SubsidyScheme.None;
    }

    private static SubsidyResult ApplyBestPlan(InvoiceDto invoice, List<ISubsidyPlan> plans)
        {
        var subTotal = invoice.SubTotal.GetValueOrDefault();
        var total = NumberUtils.RoundUp(subTotal * (1 + invoice.GstRate));

        var best = plans.Select(x => x.Calculate(invoice)).MaxBy(x => x.Benefit) ?? SubsidyResult.None;

        invoice.Total = total;
        invoice.Tax = total - subTotal;
        invoice.AppliedScheme = best.Scheme;
        invoice.Discount = best.Subsidy + invoice.InvoiceLineItem.Sum(x => x.Discount.GetValueOrDefault());
        invoice.GstAbsorbed = best.GstAbsorbed + invoice.InvoiceLineItem.Sum(x => x.GstAbsorbed.GetValueOrDefault());
        invoice.NetPayable = total - invoice.Discount - invoice.GstAbsorbed;

        return best;
    }

    private static void ApplyMedisave(InvoiceDto invoice, SubsidyResult applied, decimal balance)
    {
        var nonCdmp = invoice.InvoiceLineItem
            .Where(x => !x.EligibleScheme.HasFlag(SubsidyScheme.Hsg))
            .ToList();
        var nonCdmpSubTotal = nonCdmp.Sum(x => x.LineTotal.GetValueOrDefault());
        var lineBenefit = nonCdmp.Sum(x => x.Discount.GetValueOrDefault() + x.GstAbsorbed.GetValueOrDefault());
        var nonCdmpPayable = NumberUtils.RoundUp(nonCdmpSubTotal * (1 + invoice.GstRate)) - applied.NonCdmpSubsidy - lineBenefit;
        var cdmpPayable = Math.Max(0m, invoice.NetPayable.GetValueOrDefault() - nonCdmpPayable);

        var deduction = MedisaveClaim.Deduction(cdmpPayable, balance, invoice.VisitType, invoice.IsHSG, DateTime.Today.Year);

        invoice.MedisaveDeduction = deduction;
        invoice.CashPayable = invoice.NetPayable - deduction;
    }
}