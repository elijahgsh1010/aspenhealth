using System.ComponentModel.DataAnnotations;
using Aspenhealth.Core;
using Aspenhealth.Domain.Shared;

namespace Aspenhealth.Domain.Conditions;

public class Drug : IEntity<long>
{
    [Key]
    public long Id { get; set; }
    
    public string ConceptId { get; set; }
    
    public string Name { get; set; }
    
    public string PreferredName { get; set; }
    
    public decimal UnitPrice { get; set; }
    
    public DrugScheme Scheme { get; set; } 
}