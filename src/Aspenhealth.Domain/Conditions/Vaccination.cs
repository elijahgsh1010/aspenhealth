using System.ComponentModel.DataAnnotations;
using Aspenhealth.Core;
using Aspenhealth.Core.Utility;
using Aspenhealth.Core.Utility.ExtraProperties;

namespace Aspenhealth.Domain.Conditions;

public class Vaccination : IEntity<int>, IHasExtraProperties
{
    public Vaccination()
    {
        
    }
    
    [Key]
    public int Id { get; set; }
    
    public string Name { get; set; }
    
    public string Description { get; set; }
    
    public ExtraPropertyDictionary ExtraProperties { get; set; }
}