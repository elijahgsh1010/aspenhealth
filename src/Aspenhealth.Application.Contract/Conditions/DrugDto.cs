namespace Aspenhealth.Application.Contract.Conditions;

public class DrugDto
{
    public int Id { get; set; }
    public string Category { get; set; } 
    public string Medication { get; set; } 
    public string Subsidy { get; set; }
    public string Unit { get; set; }
    public decimal UnitPrice { get; set; }
    public string UsualDose { get; set; } 
    public int DaysSupply { get; set; }
    public int Quantity { get; set; }
    public decimal LineTotal { get; set; }
}