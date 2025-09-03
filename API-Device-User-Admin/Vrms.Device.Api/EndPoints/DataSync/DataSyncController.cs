using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using Vrms.Device.Application.Features.DataSync.Query.Table;
using Vrms.Device.Application.Features.Employee.Query.Table;

namespace Vrms.Device.Api.EndPoints.DataSync;

[Produces("application/json")]
[ApiController]
public class DataSyncController(IMediator mediator, IHttpContextAccessor httpContextAccessor) : ControllerBase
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
    [Route("api/v{version:apiVersion}/DataSync/Get")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetTableGroup(ISender sender,
        [FromQuery] DataSyncQuery dataSyncQuery, CancellationToken cancellation)
    {
        try
        {
            var result = await mediator.Send(dataSyncQuery, cancellation);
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