using System.ComponentModel.DataAnnotations;
using Aspenhealth.Core;

namespace Aspenhealth.Domain.Billing;

public class InvoiceLineItem : IEntity<Guid>
{
    [Key]
    public Guid Id { get; set; }
    
    public Guid InvoiceId { get; set; }
}