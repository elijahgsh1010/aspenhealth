namespace Aspenhealth.Domain.Shared;

public enum ChasCardTier
{
    None = 1,
    Green,
    Orange,
    Blue,
    PublicAssistance,
}

public enum ChasTier
{
    None = 1,
    Green,
    Orange,
    Blue,
    MerdekaGreen, 
    MerdekaOrangeBlue,
    PioneerGreen,      
    PioneerOrangeBlue,
    PublicAssistance
}

public static class ChasCardTierExtensions
{
    public static ChasTier ToChasTier(this ChasCardTier input, int birthYear)
    {
        if (input == ChasCardTier.PublicAssistance) return ChasTier.PublicAssistance;

        var hasOrangeOrBlue = input is ChasCardTier.Orange or ChasCardTier.Blue;
        
        if(IsPioneer(birthYear)) return hasOrangeOrBlue ? ChasTier.PioneerOrangeBlue : ChasTier.PioneerGreen;
        if(IsMerdeka(birthYear)) return hasOrangeOrBlue ? ChasTier.MerdekaOrangeBlue : ChasTier.MerdekaGreen;
        
        return input switch
        {
            ChasCardTier.Blue   => ChasTier.Blue,
            ChasCardTier.Orange => ChasTier.Orange,
            ChasCardTier.Green  => ChasTier.Green,
            _                   => ChasTier.None
        };
    }
    
    public static bool IsPioneer(int birthYear) => birthYear <= 1949;

    public static bool IsMerdeka(int birthYear) => birthYear is >= 1950 and <= 1959;
}
