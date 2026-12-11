namespace Aspenhealth.Application.Contract.Conditions;

public class MedicalConditionDto
{
    public long ConceptId { get; set; }
    public string FSN { get; set; } = string.Empty;
    public string USPreferredTerm { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public bool IsCDMP { get; set; }
}