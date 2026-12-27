using Aspenhealth.Application.Billing;
using Aspenhealth.Application.Contract.Billing;
using Aspenhealth.Application.Contract.Visits;
using Aspenhealth.Core.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace Aspenhealth.Controllers;

[ApiController]
[Route("api/billing")]
public class BillingController : ControllerBase
{
    private readonly BillingAppService _billingAppService;

    public BillingController(BillingAppService billingAppService)
    {
        _billingAppService = billingAppService;
    }

    [HttpPost("calculate")]
    public async Task<ActionResult<InvoiceDto>> Calculate(CreateVisitDto input)
    {
        try
        {
            return await _billingAppService.Calculate(input);
        }
        catch (UserFriendlyException ex)
        {
            return BadRequest(ex.Message);
        }
    }
}
