using Aspenhealth.Domain.Shared;

namespace Aspenhealth.Application.Contract.Billing;

public interface ISubsidyPlan
{
    bool IsApplicable(InvoiceDto invoice);

    SubsidyResult Calculate(InvoiceDto invoice);
}

public record SubsidyResult(SubsidyScheme Scheme, decimal Subsidy, decimal GstAbsorbed, decimal NonCdmpSubsidy = 0m)
{
    public static readonly SubsidyResult None = new(SubsidyScheme.None, 0m, 0m);

    public decimal Benefit => Subsidy + GstAbsorbed;
}
