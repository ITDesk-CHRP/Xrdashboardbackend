using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using Vrms.Device.Application.Features.DataSync.Query.Table;
using Vrms.Device.Application.Features.System.Query;

namespace Vrms.Device.Api.EndPoints.System;

[Produces("application/json")]
[ApiController]
public class AppConfigController(IMediator mediator, IHttpContextAccessor httpContextAccessor) : ControllerBase
{
    

    //
    // [HttpGet]
    // [EnableCors("CorsPolicyAny")]
    // [ApiVersion("1.0")]
    // [Route("api/v{version:apiVersion}/Department/GetAutoComplete")]
    // [ProducesResponseType(StatusCodes.Status200OK)]
    // public async Task<IActionResult> GetAutoCompleteCategory(ISender sender,
    //     [FromQuery] AutoCompleteDepartmentQuery autoCompleteDepartmentQuery,
    //     CancellationToken cancellation)
    // {
    //     var result = await mediator.Send(autoCompleteDepartmentQuery, cancellation);
    //     return Ok(result);
    // }
    //
    [HttpGet]
    [EnableCors("CorsPolicyAny")]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/AppConfig/Get")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAppConfig(ISender sender,
        [FromQuery] AppConfigQuery appConfigQuery, CancellationToken cancellation)
    {
        try
        {
            var result = await mediator.Send(appConfigQuery, cancellation);
            return Ok(result);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
       
    }
    //
    // [HttpPatch]
    // [EnableCors("CorsPolicyAny")]
    // // [Authorize(Roles = "Admin")]
    // [ApiVersion("1.0")]
    // [Route("api/v{version:apiVersion}/Department/Update")]
    // [ProducesResponseType(StatusCodes.Status200OK)]
    // public async Task<IActionResult> UpdateGroup(UpdateDepartmentCommands updateDepartmentCommands,
    //     CancellationToken cancellation)
    // {
    //     var result = await mediator.Send(updateDepartmentCommands, cancellation);
    //     if (result.IsSuccess)
    //         return Ok(result);
    //     return BadRequest(result);
    // }
    //
    // [HttpDelete]
    // [EnableCors("CorsPolicyAny")]
    // // [Authorize(Roles = "Admin")]
    // [ApiVersion("1.0")]
    // [Route("api/v{version:apiVersion}/Department/Delete")]
    // [ProducesResponseType(StatusCodes.Status200OK)]
    // public async Task<IActionResult> DeleteGroup(DeleteDepartmentCommands deleteDepartmentCommands,
    //     CancellationToken cancellation)
    // {
    //     var result = await mediator.Send(deleteDepartmentCommands, cancellation);
    //     if (result.IsSuccess)
    //         return Ok(result);
    //     return BadRequest(result);
    // }
}