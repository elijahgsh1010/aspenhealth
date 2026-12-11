using Aspenhealth.Domain.Conditions;
using Aspenhealth.Domain.Shared;

namespace Aspenhealth.Domain.Visits;

public class Visit
{
    public Guid Id { get; set; }
    
    public DateTime CreationTime { get; set; }
    
    public Guid PatientId { get; set; }
    
    public Guid ClinicId { get; set; }
    
    public ChasCardTier ChasCardTier { get; set; }
    
    public GenerationType GenerationType { get; set; }
    
    public VisitType VisitType { get; set; }
    
    public ICollection<Diagnosis> Diagnoses { get; set; } = new List<Diagnosis>();
}