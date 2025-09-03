using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using Vrms.Common.Error.Result;
using Vrms.Licence.Application.Features.License.Commands;
using Vrms.Licence.Application.Features.License.Query;

namespace Vrms.Licence.Api.Endpoint.Licence;

[Produces("application/json")]
[ApiController]
public class LicenceController(IMediator mediator, IHttpContextAccessor httpContextAccessor) : ControllerBase
{
    [HttpPost]
    [EnableCors("CorsPolicyAny")]
    // [Authorize(Roles = "Admin")]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/Identity/Licence/Create")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> LicenceRegistration(
        LicenseRequestCommands licenseRequestCommands,
        CancellationToken cancellation)
    {
        try
        {
            var result = await mediator.Send(licenseRequestCommands, cancellation);
            if (result.IsSuccess)
                return Ok(result);
            return NotFound(new Result("NOT_FOUND", "Low",
                [new ResponseDetails { Code = "NOT_FOUND", Message = "No categories found." }]));
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
      
    }
    
    [HttpGet]
    [EnableCors("CorsPolicyAny")]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/Identity/Licence/GetTable")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> OrganizationIdentityQuery(ISender sender,
        [FromQuery] LicenceQuery licenceQuery, CancellationToken cancellation)
    {
        try
        {
            var result = await mediator.Send(licenceQuery, cancellation);
            return Ok(result);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    // [HttpGet]
    // [EnableCors("CorsPolicyAny")]
    // [ApiVersion("1.0")]
    // [Route("api/v{version:apiVersion}/Identity/Organization/OrganizationDetail")]
    // [ProducesResponseType(StatusCodes.Status200OK)]
    // public async Task<IActionResult> GetDashboardHeader(ISender sender,
    //     [FromQuery] OrganizationQuery organizationQuery, CancellationToken cancellation)
    // {
    //     try
    //     {
    //         var result = await mediator.Send(organizationQuery, cancellation);
    //         return Ok(result);
    //     }
    //     catch (Exception e)
    //     {
    //         Console.WriteLine(e);
    //         throw;
    //     }
    // }
    // [HttpGet]
    // [EnableCors("CorsPolicyAny")]
    // [ApiVersion("1.0")]
    // [Route("api/v{version:apiVersion}/AllServiceStopQuery")]
    // [ProducesResponseType(StatusCodes.Status200OK)]
    // public async Task<IActionResult> GetServiceStopQuery(CancellationToken cancellation)
    // {
    //     var fullHost = httpContextAccessor.HttpContext?.Request.Host.Host;
    //
    //     // Assuming your main domain is 'avanyacrm.com'
    //     var mainDomain = "localhost";
    //
    //     // Extract the subdomain (axis in axis.avanyacrm.com)
    //     var subdomain = fullHost.Replace($".{mainDomain}", "");
    //
    //     if (subdomain != fullHost) // Valid subdomain exists
    //     {
    //         return Ok(new { Subdomain = subdomain, Message = $"Welcome, {subdomain}!" });
    //     }
    //     else
    //     {
    //         return BadRequest(new { Message = "No valid subdomain found." });
    //     }
    // }
}