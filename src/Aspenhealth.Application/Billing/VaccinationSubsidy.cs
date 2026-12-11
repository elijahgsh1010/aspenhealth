using Aspenhealth.Application.Contract.Conditions;
using Aspenhealth.Domain.Shared;

namespace Aspenhealth.Application.Billing;

public static class VaccinationSubsidy
{
    public static (decimal Subsidy, decimal GstAbsorbed) For(VaccinationDto vaccine, ChasTier tier, bool isHsg, decimal gstRate)
    {
        var cap = Cap(vaccine, tier, isHsg);
        if (cap is null) return (0m, 0m);

        var gst = NumberUtils.RoundUp(vaccine.ClinicCharge * gstRate);
        var benefit = Math.Max(0m, vaccine.ClinicCharge + gst - cap.Value);
        var gstAbsorbed = Math.Min(benefit, gst);

        return (benefit - gstAbsorbed, gstAbsorbed);
    }

    public static string? IneligibleReason(VaccinationDto vaccine, int age, Gender? gender, bool hasQualifyingCondition)
    {
        const int adultAge = 18;

        if (age < adultAge) return "Not subsidised: the adult schedule starts at age 18.";

        if (vaccine.Gender is not null && vaccine.Gender != gender) return $"Not subsidised: recommended for {vaccine.Gender.ToString()!.ToLowerInvariant()}s only.";

        var byAge = age >= vaccine.FromAge && age <= (vaccine.ToAge ?? int.MaxValue);
        var byConfirmation = hasQualifyingCondition && vaccine.NeedsConfirmation;
        if (byAge || byConfirmation) return null;

        return $"Not subsidised. Recommended for: {vaccine.EligibilityNote}.";
    }

    private static decimal? Cap(VaccinationDto vaccine, ChasTier tier, bool isHsg)
    {
        if (tier == ChasTier.PublicAssistance) return 0m;

        var cardCap = tier switch
        {
            ChasTier.PioneerGreen or ChasTier.PioneerOrangeBlue => vaccine.PioneerCap,
            ChasTier.MerdekaGreen or ChasTier.MerdekaOrangeBlue or ChasTier.Blue or ChasTier.Orange => vaccine.MerdekaBlueOrangeCap,
            _ => vaccine.GreenNonChasCap
        };

        return isHsg ? vaccine.HsgCap ?? cardCap : cardCap;
    }
}
