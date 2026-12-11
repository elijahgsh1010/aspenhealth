using Aspenhealth.Application.Contract.Samples;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Aspenhealth.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SampleController : ControllerBase
{
    private readonly ISampleAppService _sampleAppService;
    
    public SampleController(ISampleAppService sampleAppService)
    {
        _sampleAppService = sampleAppService;
    }

    [HttpPost]
    [Route("create-sample")]
    [Authorize]
    public Task Create(CreateSampleInput input)
    {
        return _sampleAppService.Create(input);
    }
    
    
    
}