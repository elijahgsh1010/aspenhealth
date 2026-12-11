using Aspenhealth.Core;
using Aspenhealth.Core.Utility;
using Aspenhealth.Core.Utility.ExtraProperties;
using Microsoft.AspNetCore.Identity;

namespace Aspenhealth.Domain;

public class AppUser : IdentityUser, IHasExtraProperties, IEntity<string>
{
    public DateTime? DateOfBirth { get; set; }
    
    public string Name { get; set; }
    
    public string Surname { get; set; }
    
    public string ExtensionData { get; set; }
    
    public DateTime CreationTime { get; set; }
    
    public bool IsActive { get; set; }
    
    public ExtraPropertyDictionary ExtraProperties { get; set; } = new ExtraPropertyDictionary();

    public AppUser()
    {
        
    }
    
}