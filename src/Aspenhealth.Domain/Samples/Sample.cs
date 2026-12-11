using Aspenhealth.Core;

namespace Aspenhealth.Domain.Samples;

public class Sample : IEntity<Guid>
{
    public virtual Guid Id { get; set; }
    
    public virtual string Title { get; set; }
    
    public virtual string Description { get; set; }
    
    public virtual DateTime CreationTime { get; set; }
    
    public virtual Guid CreatorId { get; set; }

    public Sample()
    {
        
    }

}