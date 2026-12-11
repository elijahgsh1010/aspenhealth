using Aspenhealth.Domain.Shared;

namespace Aspenhealth.Application.Contract.Conditions;

public class VaccinationDto
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string EligibilityNote { get; set; }
    public decimal ClinicCharge { get; set; }

    public decimal? HsgCap { get; set; }
    public decimal? PioneerCap { get; set; }
    public decimal? MerdekaBlueOrangeCap { get; set; }
    public decimal? GreenNonChasCap { get; set; }

    public Gender? Gender { get; set; }
    public int? FromAge { get; set; }
    public int? ToAge { get; set; }

    public bool NeedsConfirmation { get; set; }
}
