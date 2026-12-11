namespace Aspenhealth.Application.Contract.Conditions;

public class PrescriptionDto
{
    public Guid Id { get; set; }
    
    public long DrugId { get; set; }
    
    public int Quantity { get; set; }
    
    public string? Remarks { get; set; }
}