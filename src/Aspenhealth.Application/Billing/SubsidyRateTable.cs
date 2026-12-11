using Aspenhealth.Domain.Shared;

namespace Aspenhealth.Application.Billing;

public class SubsidyRateTable
{
    private static readonly Dictionary<ChasTier, SubsidyRate> SubsidyRates = new()
    {
        // acute chronic complex sdl maf 
        // [ChasTier.None] = new(0m, 0m, 0m, 0m, 0m, 0m, 0m, 0m, 5m),
        // [ChasTier.Green] = new(0m, 28m, 40m, 112m, 160m, 80m, 110m, 0.50m, 5m),
        // [ChasTier.Orange] = new(10m, 50m, 80m, 200m, 320m, 130m, 210m, 0.75m, 2m),
        // [ChasTier.Blue] = new(18.50m, 80m, 125m, 320m, 500m, 210m, 330m, 0.75m, 2m),
        // [ChasTier.Merdeka] = new(23.50m, 85m, 130m, 340m, 520m, 230m, 350m, 0.8125m, 2m),
        // [ChasTier.Pioneer] = new(28.50m, 90m, 135m, 360m, 540m, 240m, 360m, 0.875m, 0m),
    };
}