using System.ComponentModel.DataAnnotations;
using Aspenhealth.Core;
using Aspenhealth.Core.Utility;
using Aspenhealth.Core.Utility.ExtraProperties;

namespace Aspenhealth.Domain.Conditions;

public class Prescription : IEntity<Guid>, IHasExtraProperties
{
    [Key]
    public Guid Id { get; set; }
    
    public long DrugId { get; set; }
    
    public Drug Drug { get; set; }
    
    public int Quantity { get; set; }
    
    public string Remarks { get; set; }
    
    public ExtraPropertyDictionary ExtraProperties { get; set; }
}

