using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using Vrms.Customer.Application.Features.Employee.Commands.Create;
using Vrms.Customer.Application.Features.Employee.Commands.Upload;
using Vrms.Customer.Application.Features.Employee.Query.Table;
using Vrms.Customer.Application.Features.Event.Commands.Create;
using Vrms.Customer.Application.Features.Event.Commands.Invite;
using Vrms.Customer.Application.Features.Event.Commands.Start;
using Vrms.Customer.Application.Features.Event.Query.Detail;

namespace Vrms.Customer.Api.EndPoints.Event;

[Produces("application/json")]
[ApiController]
public class EventController(IMediator mediator, IHttpContextAccessor httpContextAccessor) : ControllerBase
{
    [HttpPost]
    [EnableCors("CorsPolicyAny")]
    // [Authorize(Roles = "Admin")]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/Event/Create")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> CreateEvent(CreateEventCommands createEventCommands,
        CancellationToken cancellation)
    {
        try
        {
            var result = await mediator.Send(createEventCommands, cancellation);
            if (result.IsSuccess)
                return Ok(result);
            return BadRequest(result);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
      
    }
    
    [HttpPost]
    [EnableCors("CorsPolicyAny")]
    // [Authorize(Roles = "Admin")]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/Event/Invite")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> UploadExcel(EventInviteEventCommands eventInviteEventCommands,CancellationToken cancellation)
    {
        
        var result = await mediator.Send(eventInviteEventCommands, cancellation);
        if (result.IsSuccess)
            return Ok(result);
        return BadRequest(result);
    }
    
    [HttpPost]
    [EnableCors("CorsPolicyAny")]
    // [Authorize(Roles = "Admin")]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/Event/StartEnd")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> EventStart(StartEventCommands startEventCommands,CancellationToken cancellation)
    {
        
        var result = await mediator.Send(startEventCommands, cancellation);
        if (result.IsSuccess)
            return Ok(result);
        return BadRequest(result);
    }

    //
    [HttpGet]
    [EnableCors("CorsPolicyAny")]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/Event/Calander")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAutoCompleteCategory(ISender sender,
        [FromQuery] EventDetailCalanderQuery eventDetailCalanderQuery,
        CancellationToken cancellation)
    {
        var result = await mediator.Send(eventDetailCalanderQuery, cancellation);
        return Ok(result);
    }
    //
    // [HttpGet]
    // [EnableCors("CorsPolicyAny")]
    // [ApiVersion("1.0")]
    // [Route("api/v{version:apiVersion}/Employee/GetTable")]
    // [ProducesResponseType(StatusCodes.Status200OK)]
    // public async Task<IActionResult> GetTableGroup(ISender sender,
    //     [FromQuery] TableEmployeeQuery tableEmployeeQuery, CancellationToken cancellation)
    // {
    //     try
    //     {
    //         var result = await mediator.Send(tableEmployeeQuery, cancellation);
    //         return Ok(result);
    //     }
    //     catch (Exception e)
    //     {
    //         Console.WriteLine(e);
    //         throw;
    //     }
    //    
    // }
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