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
        var (invoice, vaccinations) = await GenerateInvoice(input);
        return InvoiceSettlement.Apply(invoice, vaccinations, input.MedisaveBalance);
    }

    private async Task<(InvoiceDto Invoice, List<VaccinationCharge> Vaccinations)> GenerateInvoice(CreateVisitDto input)
    {
        if (input.Diagnoses is not { Count: > 0 } && input.Vaccinations is not { Count: > 0 })
        {
            throw new UserFriendlyException("Add at least one diagnosis or vaccination.");
        }

        if (input.Vaccinations is { Count: > 0 } && input.Gender is null)
        {
            throw new UserFriendlyException("The patient's gender is required for a vaccination.");
        }

        if (input.IsHsg && input.Age < CreateVisitDto.HealthierSgMinimumAge)
        {
            throw new UserFriendlyException("Healthier SG enrolment is only available from age 40.");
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
        var vaccinations = new List<VaccinationCharge>();

        foreach (var vaccination in input.Vaccinations)
        {
            var vaccine = vaccines[vaccination.VaccineId];
            var line = new InvoiceLineItemDto(vaccine.Id.ToString(), LineTypeConsts.Vaccination, vaccine.ClinicCharge, 1)
            {
                Description = vaccine.Name
            };

            invoice.InvoiceLineItem.Add(line);
            vaccinations.Add(new VaccinationCharge(
                line, vaccine, input.Age.Value, input.Gender, vaccination.HasQualifyingCondition));
        }

        return (invoice, vaccinations);
    }

    private static SubsidyScheme EligibleSchemeFor(MedicalConditionDto condition)
    {
        if (condition.IsCDMP) return SubsidyScheme.Chas | SubsidyScheme.Hsg;

        return condition.Type.Equals("Acute", StringComparison.OrdinalIgnoreCase) ? SubsidyScheme.Chas : SubsidyScheme.None;
    }
}
