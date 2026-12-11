namespace Aspenhealth.Application.Billing.HSG;

public class HsgSubsidyRate
{
    public decimal Simple { get; set; }
    public decimal Complex { get; set; }
    public decimal Sdl { get; set; }
    public decimal Maf { get; set; }

    public HsgSubsidyRate()
    {
        
    }

    public HsgSubsidyRate(decimal simple, decimal complex, decimal sdl, decimal maf)
    {
        Simple = simple;
        Complex = complex;
        Sdl = sdl;
        Maf = maf;
    }
}