using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using Vrms.Common.Error.Result;
using Vrms.Licence.Application.Features.DeviceManagement.Commands;
using Vrms.Licence.Application.Features.DeviceManagement.Query;
using Vrms.Licence.Application.Features.File.Commands;
using Vrms.Licence.Application.Features.File.Query;

namespace Vrms.Licence.Api.Endpoint.DeviceManagement;

[Produces("application/json")]
[ApiController]
public class DeviceManagementController(IMediator mediator, IHttpContextAccessor httpContextAccessor) : ControllerBase
{
    [HttpPost]
    [EnableCors("CorsPolicyAny")]
    // [Authorize(Roles = "Admin")]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/device/request")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> CreateFile(
        DeviceRequestCommands deviceRequestCommands,
        CancellationToken cancellation)
    {
        try
        {
            var result = await mediator.Send(deviceRequestCommands, cancellation);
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
    //
    //
    // [HttpPost]
    // [EnableCors("CorsPolicyAny")]
    // // [Authorize(Roles = "Admin")]
    // [ApiVersion("1.0")]
    // [Route("api/v{version:apiVersion}/FileManager/Update")]
    // [ProducesResponseType(StatusCodes.Status200OK)]
    // public async Task<IActionResult> CreateFile(
    //     FileUpdateRequestCommands fileUpdateRequestCommands,
    //     CancellationToken cancellation)
    // {
    //     try
    //     {
    //         var result = await mediator.Send(fileUpdateRequestCommands, cancellation);
    //         if (result.IsSuccess)
    //             return Ok(result);
    //         return NotFound(new Result("NOT_FOUND", "Low",
    //             [new ResponseDetails { Code = "NOT_FOUND", Message = "No categories found." }]));
    //     }
    //     catch (Exception e)
    //     {
    //         Console.WriteLine(e);
    //         throw;
    //     }
    //    
    // }
    //
    //
    [HttpGet]
    [EnableCors("CorsPolicyAny")]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/device/GetFile")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> OrganizationIdentityQuery(ISender sender,
        [FromQuery] DeviceManagementQuery deviceManagementQuery, CancellationToken cancellation)
    {
        try
        {
            var result = await mediator.Send(deviceManagementQuery, cancellation);
            return Ok(result);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }
    //
    // [HttpGet]
    // [EnableCors("CorsPolicyAny")]
    // [ApiVersion("1.0")]
    // [Route("api/v{version:apiVersion}/FileManager/EditFile")]
    // [ProducesResponseType(StatusCodes.Status200OK)]
    // public async Task<IActionResult> GetOrganizationProfile(ISender sender,
    //     [FromQuery] FileManagementEditQuery fileManagementEditQuery, CancellationToken cancellation)
    // {
    //     try
    //     {
    //         var result = await mediator.Send(fileManagementEditQuery, cancellation);
    //         return Ok(result);
    //     }
    //     catch (Exception e)
    //     {
    //         Console.WriteLine(e);
    //         throw;
    //     }
    // }
    //
    // [HttpGet]
    // [EnableCors("CorsPolicyAny")]
    // [ApiVersion("1.0")]
    // [Route("api/v{version:apiVersion}/Identity/ChildOrganization/GetTable")]
    // [ProducesResponseType(StatusCodes.Status200OK)]
    // public async Task<IActionResult> OrganizationIdentityQuery(ISender sender,
    //     [FromQuery] ChildOrganizationQuery childOrganizationQuery, CancellationToken cancellation)
    // {
    //     try
    //     {
    //         var result = await mediator.Send(childOrganizationQuery, cancellation);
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
    // [Route("api/v{version:apiVersion}/Identity/Organization/GetAutoComplete")]
    // [ProducesResponseType(StatusCodes.Status200OK)]
    // public async Task<IActionResult> GetAutoCompleteCategory(ISender sender,
    //     [FromQuery] AutoCompleteOrganizationQuery autoCompleteOrganizationQuery, CancellationToken cancellation)
    // {
    //     try
    //     {
    //         var result = await mediator.Send(autoCompleteOrganizationQuery, cancellation);
    //         return Ok(result);
    //     }
    //     catch (Exception e)
    //     {
    //         Console.WriteLine(e);
    //         throw;
    //     }
    //     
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