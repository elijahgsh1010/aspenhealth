using Aspenhealth.Application.Contract.Billing;
using Aspenhealth.Application.Contract.Conditions;
using Aspenhealth.Domain.Shared;

namespace Aspenhealth.Application.Billing;

/// <summary>
/// A vaccination line on a draft invoice, plus the catalog and patient facts needed to settle it.
/// </summary>
public sealed class VaccinationCharge
{
    public VaccinationCharge(
        InvoiceLineItemDto line,
        VaccinationDto vaccine,
        int age,
        Gender? gender,
        bool hasQualifyingCondition)
    {
        Line = line;
        Vaccine = vaccine;
        Age = age;
        Gender = gender;
        HasQualifyingCondition = hasQualifyingCondition;
    }

    public InvoiceLineItemDto Line { get; }
    public VaccinationDto Vaccine { get; }
    public int Age { get; }
    public Gender? Gender { get; }
    public bool HasQualifyingCondition { get; }
}
