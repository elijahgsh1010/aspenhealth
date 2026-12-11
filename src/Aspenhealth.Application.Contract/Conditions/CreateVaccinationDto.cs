namespace Aspenhealth.Application.Contract.Conditions;

public class CreateVaccinationDto
{
    public int VaccineId { get; set; }

    public bool HasQualifyingCondition { get; set; }
}
