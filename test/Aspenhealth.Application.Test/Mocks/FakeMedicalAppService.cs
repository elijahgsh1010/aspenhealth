using Aspenhealth.Application.Contract.Billing;
using Aspenhealth.Application.Contract.Conditions;
using Aspenhealth.Application.Medical;
using Microsoft.AspNetCore.Hosting;

namespace Aspenhealth.Application.Test.Mocks;

public class FakeMedicalAppService : MedicalAppService
{
    // conditions
    public const long Diabetes = 1;
    public const long Hypertension = 2;
    public const long Cold = 3;
    public const long Reflux = 4; // chronic, not on the CDMP list

    // drugs
    public const long Panadol = 1;      // not listed, 3.67
    public const long ListedTablet = 2; // SDL, 30 x 0.35 = 10.50
    public const long Pen = 3;          // MAF, 4 x 30.80 = 123.20

    public FakeMedicalAppService(IWebHostEnvironment env) : base(env)
    {
    }

    public override Task<List<DrugDto>> GetAllDrugs() => Task.FromResult(new List<DrugDto>
    {
        Drug(Panadol, "Panadol", string.Empty, 3.67m, 1),
        Drug(ListedTablet, "Listed tablet", LineTypeConsts.SDLDrug, 0.35m, 30),
        Drug(Pen, "Pen", LineTypeConsts.MAFDrug, 30.80m, 4)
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
