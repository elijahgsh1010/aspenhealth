namespace Aspenhealth.Domain.Shared;

public class NumberUtils
{
    public static decimal RoundUp(decimal amount, int decimalPlaces = 2)
    {
        return Math.Round(amount, decimalPlaces, MidpointRounding.AwayFromZero);
    }
}