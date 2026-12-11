using Aspenhealth.Application.Contract.Billing;
using Aspenhealth.Application.Contract.Conditions;
using Aspenhealth.Application.Medical;
using Aspenhealth.Domain.Shared;
using Microsoft.AspNetCore.Hosting;

namespace Aspenhealth.Application.Test.Mocks;

public class FakeMedicalAppService : MedicalAppService
{
    public const long Diabetes = 1;
    public const long Hypertension = 2;
    public const long Cold = 3;
    public const long Reflux = 4; // chronic, not on the CDMP list

    public const long Panadol = 1;      // not listed, 3.67
    public const long ListedTablet = 2; // SDL, 30 x 0.35 = 10.50
    public const long Pen = 3;          // MAF, 4 x 30.80 = 123.20
    public const long Meds80 = 4;       // SDL, 80.00
    public const long Meds180 = 5;      // SDL, 180.00

    public const int Flu = 1;           // 45.00; caps HSG 0, PG 9, MG/Blue/Orange 18, Green/none 35
    public const int Shingles = 2;      // 400.00; no HSG price; caps 38, 75, 150
    public const int Hpv = 3;           // 150.00; females 18 to 26
    public const int Tdap = 4;          // 80.00; pregnant women

    public FakeMedicalAppService(IWebHostEnvironment env) : base(env)
    {
    }

    public override Task<List<DrugDto>> GetAllDrugs() => Task.FromResult(new List<DrugDto>
    {
        Drug(Panadol, "Panadol", string.Empty, 3.67m, 1),
        Drug(ListedTablet, "Listed tablet", LineTypeConsts.SDLDrug, 0.35m, 30),
        Drug(Pen, "Pen", LineTypeConsts.MAFDrug, 30.80m, 4),
        Drug(Meds80, "Three months of tablets", LineTypeConsts.SDLDrug, 80m, 1),
        Drug(Meds180, "Three months of several tablets", LineTypeConsts.SDLDrug, 180m, 1)
    });

    public override Task<List<VaccinationDto>> GetAllVaccinations() => Task.FromResult(new List<VaccinationDto>
    {
        new() { Id = Flu, Name = "Flu", ClinicCharge = 45m, HsgCap = 0m, PioneerCap = 9m, MerdekaBlueOrangeCap = 18m, GreenNonChasCap = 35m, FromAge = 65, NeedsConfirmation = true },
        new() { Id = Shingles, Name = "Shingles", ClinicCharge = 400m, HsgCap = null, PioneerCap = 38m, MerdekaBlueOrangeCap = 75m, GreenNonChasCap = 150m, FromAge = 60, NeedsConfirmation = true },
        new() { Id = Hpv, Name = "HPV", ClinicCharge = 150m, MerdekaBlueOrangeCap = 23m, GreenNonChasCap = 45m, Gender = Gender.Female, FromAge = 18, ToAge = 26 },
        new() { Id = Tdap, Name = "Tdap", ClinicCharge = 80m, MerdekaBlueOrangeCap = 20m, GreenNonChasCap = 40m, Gender = Gender.Female, NeedsConfirmation = true }
    });

    public override Task<List<MedicalConditionDto>> GetAllMedicalCondition() => Task.FromResult(new List<MedicalConditionDto>
    {
        Condition(Diabetes, "Diabetes", "Chronic", isCdmp: true),
        Condition(Hypertension, "Hypertension", "Chronic", isCdmp: true),
        Condition(Cold, "Common cold", "Acute", isCdmp: false),
        Condition(Reflux, "Reflux", "Chronic", isCdmp: false)
    });

    private static DrugDto Drug(long id, string name, string subsidy, decimal unitPrice, int quantity) => new()
    {
        Id = (int)id,
        Medication = name,
        Subsidy = subsidy,
        UnitPrice = unitPrice,
        Quantity = quantity
    };

    private static MedicalConditionDto Condition(long id, string name, string type, bool isCdmp) => new()
    {
        ConceptId = id,
        FSN = name,
        USPreferredTerm = name,
        Type = type,
        IsCDMP = isCdmp
    };
}
