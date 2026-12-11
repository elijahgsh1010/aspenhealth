namespace Aspenhealth.Domain.Shared;

public enum ChasCardTier
{
    None = 1,
    Green,
    Orange,
    Blue,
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
    PioneerOrangeBlue
}

public static class ChasCardTierExtensions
{
    public static ChasTier ToChasTier(this ChasCardTier input, int age = 0)
    {
        var hasOrangeOrBlue = input is ChasCardTier.Orange or ChasCardTier.Blue;
        
        if(IsMerdeka(age)) return hasOrangeOrBlue ? ChasTier.PioneerOrangeBlue : ChasTier.PioneerGreen;
        if(IsPioneer(age)) return hasOrangeOrBlue ? ChasTier.MerdekaOrangeBlue : ChasTier.MerdekaGreen;
        
        return input switch
        {
            ChasCardTier.Blue   => ChasTier.Blue,
            ChasCardTier.Orange => ChasTier.Orange,
            ChasCardTier.Green  => ChasTier.Green,
            _                   => ChasTier.None
        };
    }
    
    public static bool IsPioneer(int age)
    {
        int year = DateTime.Today.Year;
        int birthYear = year - age;
    
        return birthYear <= 1949;
    }
    
    public static bool IsMerdeka(int age)
    {
        int year = DateTime.Today.Year;
        int birthYear = year - age;

        return birthYear is >= 1950 and <= 1959;
    }
}
