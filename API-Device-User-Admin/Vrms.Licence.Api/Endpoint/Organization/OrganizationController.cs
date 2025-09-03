using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using Vrms.Common.Error.Result;
using Vrms.Licence.Application.Features.License.Query;
using Vrms.Licence.Application.Features.Organization.Commands;
using Vrms.Licence.Application.Features.Organization.Query;

namespace Vrms.Licence.Api.Endpoint.Organization;

[Produces("application/json")]
[ApiController]
public class OrganizationController(IMediator mediator, IHttpContextAccessor httpContextAccessor) : ControllerBase
{
    [HttpPost]
    [EnableCors("CorsPolicyAny")]
    // [Authorize(Roles = "Admin")]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/Identity/Organization/Register")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> OrganizationRegistration(
        OrganizationIdentityRequestCommands organizationIdentityRequestCommands,
        CancellationToken cancellation)
    {
        try
        {
            var result = await mediator.Send(organizationIdentityRequestCommands, cancellation);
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
    [Route("api/v{version:apiVersion}/Identity/Organization/GetTable")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> OrganizationIdentityQuery(ISender sender,
        [FromQuery] OrganizationIdentityQuery organizationQuery, CancellationToken cancellation)
    {
        try
        {
            var result = await mediator.Send(organizationQuery, cancellation);
            return Ok(result);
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
    [Route("api/v{version:apiVersion}/Identity/Organization/HeaderDetail")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetOrganizationProfile(ISender sender,
        [FromQuery] OrganizationIdentityHeaderQuery organizationIdentityHeaderQuery, CancellationToken cancellation)
    {
        try
        {
            var result = await mediator.Send(organizationIdentityHeaderQuery, cancellation);
            return Ok(result);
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
    [Route("api/v{version:apiVersion}/Identity/ChildOrganization/GetTable")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> OrganizationIdentityQuery(ISender sender,
        [FromQuery] ChildOrganizationQuery childOrganizationQuery, CancellationToken cancellation)
    {
        try
        {
            var result = await mediator.Send(childOrganizationQuery, cancellation);
            return Ok(result);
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
    [Route("api/v{version:apiVersion}/Identity/Organization/GetAutoComplete")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAutoCompleteCategory(ISender sender,
        [FromQuery] AutoCompleteOrganizationQuery autoCompleteOrganizationQuery, CancellationToken cancellation)
    {
        try
        {
            var result = await mediator.Send(autoCompleteOrganizationQuery, cancellation);
            return Ok(result);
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
    [Route("api/v{version:apiVersion}/Identity/Organization/LicenceDetail")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAutoCompleteCategory(ISender sender,
        [FromQuery] OrganizationLicenseQuery organizationLicenseQuery, CancellationToken cancellation)
    {
        try
        {
            var result = await mediator.Send(organizationLicenseQuery, cancellation);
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