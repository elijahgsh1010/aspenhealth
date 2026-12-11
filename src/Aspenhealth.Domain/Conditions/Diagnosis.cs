using System.ComponentModel.DataAnnotations;
using Aspenhealth.Core;
using Aspenhealth.Core.Utility;
using Aspenhealth.Core.Utility.ExtraProperties;
using Aspenhealth.Domain.Shared;

namespace Aspenhealth.Domain.Conditions;

public class Diagnosis : IEntity<Guid>, IHasExtraProperties, IHasConcurrencyStamp
{
    public Diagnosis()
    {
        
    }
    
    [Key]
    public Guid Id { get; set; }
    
    public long ConceptId { get; set; }
    
    public ICollection<Prescription> Prescriptions { get; set; } = new List<Prescription>();
    
    public bool IsPrimary { get; set; }
    
    public bool IsCDMP { get; set; }
    
    public bool HasComplication { get; set; }
    
    public DiagnosisType DiagnosisType { get; set; }
    
    public ExtraPropertyDictionary ExtraProperties { get; set; } = new ExtraPropertyDictionary();
    
    public string ConcurrencyStamp { get; set; }
}