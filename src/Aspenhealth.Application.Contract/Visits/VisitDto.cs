using System.ComponentModel.DataAnnotations;
using Aspenhealth.Application.Contract.Conditions;
using Aspenhealth.Domain.Shared;

namespace Aspenhealth.Application.Contract.Visits;

public class CreateVisitDto 
{
    public ChasCardTier ChasCardTier { get; set; }
    
    [Required]
    [Range(0, 130)]
    public int? Age { get; set; }

    [Range(0, 1_000_000)]
    public decimal MedisaveBalance { get; set; }
    
    [Required]
    [MinLength(1, ErrorMessage = "At least one diagnosis is required.")]
    public List<CreateDiagnosisDto> Diagnoses { get; set; } = new List<CreateDiagnosisDto>();
    
    public bool IsHsg { get; set; }
}