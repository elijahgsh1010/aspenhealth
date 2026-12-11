using Aspenhealth.Application.Contract.Conditions;
using Aspenhealth.Application.Medical;
using Aspenhealth.Domain.Conditions;
using Microsoft.AspNetCore.Hosting;

namespace Aspenhealth.Application.Test.Mocks;

public class FakeMedicalAppService : MedicalAppService
{
    public FakeMedicalAppService(IWebHostEnvironment env) : base(env)
    {
    }

    public override Task<List<DrugDto>> GetAllDrugs()
    {
        var drugs = new List<DrugDto>()
        {
            new DrugDto()
            {
                Medication = "Panadol",
                LineTotal = 10m,
            },
            new DrugDto()
            {
                Medication = "Diabetes med",
                LineTotal = 50m,
            },
            new DrugDto()
            {
                Medication = "hypertension med",
                LineTotal = 30m,
            },
            new DrugDto()
            {
                Medication = "Flu meds",
                LineTotal = 20m,
            }
        };
        
        return Task.FromResult(drugs);
    }

    public override Task<List<MedicalConditionDto>> GetAllMedicalCondition()
    {
        var conditions = new List<MedicalConditionDto>()
        {
            new MedicalConditionDto()
            {
                ConceptId = 1,
                FSN = "Diabetes",
                IsCDMP = true,
                Type = "Chronic",
                USPreferredTerm = "Diabetes"
            },
            new MedicalConditionDto()
            {
                ConceptId = 2,
                FSN = "Hypertension",
                IsCDMP = true,
                Type = "Chronic",
                USPreferredTerm = "Hypertension"
            },
            new MedicalConditionDto()
            {
                ConceptId = 3,
                FSN = "Flu",
                Type = "Acute",
                USPreferredTerm = "Flu"
            }
        };
        
        return Task.FromResult(conditions);
    }
}