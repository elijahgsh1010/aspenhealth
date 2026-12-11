using Aspenhealth.Domain.Shared;

namespace Aspenhealth.Application.Contract.Conditions;

public class CreateDiagnosisDto
{
    public long ConceptId { get; set; }
    
    public DiagnosisType DiagnosisType { get; set; }
    
    public bool HasComplication { get; set; }
    
    public List<PrescriptionDto> Prescriptions { get; set; } = new List<PrescriptionDto>();
}