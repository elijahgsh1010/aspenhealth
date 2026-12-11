using System.ComponentModel.DataAnnotations;
using Aspenhealth.Application.Contract.Conditions;
using Aspenhealth.Domain.Shared;

namespace Aspenhealth.Application.Contract.Visits;

public class CreateVisitDto 
{
    public ChasCardTier ChasCardTier { get; set; }
    
    [Required]
    public int Age { get; set; }
    
    public List<CreateDiagnosisDto> Diagnoses { get; set; } = new List<CreateDiagnosisDto>();
    
    public bool IsHsg { get; set; }
}