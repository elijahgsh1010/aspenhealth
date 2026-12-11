using Aspenhealth.Domain.Shared;

namespace Aspenhealth.Application.Billing;

public class SubsidyRate
{
    public SubsidyRate(decimal acute, decimal Chronic)
    {
        
    }
    
    public decimal Acute { get;  set; }
    public decimal Chronic { get;  set; }
    public decimal Complex { get;  set; }
    public decimal SDLDrug { get; set; }
    public decimal MAFDrug { get; set; }
}