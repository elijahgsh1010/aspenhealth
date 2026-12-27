using System.ComponentModel.DataAnnotations;
using Aspenhealth.Application.Contract.Conditions;
using Aspenhealth.Domain.Shared;

namespace Aspenhealth.Application.Contract.Visits;

public class CreateVisitDto : IValidatableObject
{
    public const int HealthierSgMinimumAge = 40;

    public ChasCardTier ChasCardTier { get; set; }
    
    [Required]
    [Range(0, 130)]
    public int? Age { get; set; }

    public Gender? Gender { get; set; }

    [Range(0, 1_000_000)]
    public decimal MedisaveBalance { get; set; }
    
    public List<CreateDiagnosisDto> Diagnoses { get; set; } = new List<CreateDiagnosisDto>();

    public List<CreateVaccinationDto> Vaccinations { get; set; } = new List<CreateVaccinationDto>();
    
    public bool IsHsg { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (IsHsg && Age < HealthierSgMinimumAge)
        {
            yield return new ValidationResult(
                "Healthier SG enrolment is only available from age 40.",
                [nameof(IsHsg), nameof(Age)]);
        }
    }
}