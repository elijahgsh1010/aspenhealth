using Aspenhealth.Domain.Shared;

namespace Aspenhealth.Application.Billing;

/// <summary>
/// MediSave for CDMP conditions (MediSave500/700, renamed MediSave Chronic and Preventive Care in 2027).
/// Assumes a Singapore Citizen or PR, a Healthier SG enrolee visiting their enrolled clinic, and nothing
/// claimed yet this year. Flexi-MediSave (60 and above) is not applied.
/// </summary>
public static class MedisaveClaim
{
    private const decimal CashCoPaymentRate = 0.15m;

    public static decimal Deduction(decimal cdmpPayable, decimal balance, VisitType visitType, bool isHsg, int year)
    {
        var coPayment = isHsg ? 0m : NumberUtils.RoundUp(cdmpPayable * CashCoPaymentRate);

        return Math.Min(cdmpPayable - coPayment, Math.Min(balance, AnnualLimit(visitType, year)));
    }

    private static decimal AnnualLimit(VisitType visitType, int year) => visitType switch
    {
        VisitType.Chronic => year >= 2027 ? 700m : 500m,
        VisitType.Complex => year >= 2027 ? 1000m : 700m,
        _ => 0m
    };
}
