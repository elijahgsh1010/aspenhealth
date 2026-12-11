using System.ComponentModel.DataAnnotations;
using Aspenhealth.Core;
using Aspenhealth.Core.Utility;
using Aspenhealth.Core.Utility.ExtraProperties;
using Aspenhealth.Domain.Conditions;
using Aspenhealth.Domain.Shared;

namespace Aspenhealth.Domain.Billing;

public class Invoice : IEntity<Guid>, IHasExtraProperties, IHasConcurrencyStamp
{
    [Key]
    public Guid Id { get; set; }

    public ChasCardTier ChasCardTier { get; set; } = ChasCardTier.None;
    
    public bool IsHSG { get; set; }
    
    public ICollection<Diagnosis> Diagnoses { get; set; }
    
    public ICollection<InvoiceLineItem>  InvoiceLineItems { get; set; } = new List<InvoiceLineItem>();
    
    public ExtraPropertyDictionary ExtraProperties { get; set; } = new ExtraPropertyDictionary();
    
    public string ConcurrencyStamp { get; set; }
}
