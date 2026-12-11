using Aspenhealth.Application.Contract.Conditions;
using Aspenhealth.Application.Medical;
using Microsoft.AspNetCore.Mvc;

namespace Aspenhealth.Controllers;

[ApiController]
[Route("api/medical")]
public class MedicalController : ControllerBase
{
    private readonly MedicalAppService _medicalAppService;

    public MedicalController(MedicalAppService medicalAppService)
    {
        _medicalAppService = medicalAppService;
    }

    [HttpGet("conditions")]
    public Task<List<MedicalConditionDto>> GetConditions()
    {
        return _medicalAppService.GetAllMedicalCondition();
    }

    [HttpGet("drugs")]
    public Task<List<DrugDto>> GetDrugs()
    {
        return _medicalAppService.GetAllDrugs();
    }

    [HttpGet("vaccinations")]
    public Task<List<VaccinationDto>> GetVaccinations()
    {
        return _medicalAppService.GetAllVaccinations();
    }
}
