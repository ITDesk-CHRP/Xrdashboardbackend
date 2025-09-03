using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using Vrms.Device.Application.Features.Employee.Commands;
using Vrms.Device.Application.Features.Employee.Query.Table;

namespace Vrms.Device.Api.EndPoints.Employee;

[Produces("application/json")]
[ApiController]
public class EmployeeController(IMediator mediator, IHttpContextAccessor httpContextAccessor) : ControllerBase
{
    

    [HttpPost]
    [EnableCors("CorsPolicyAny")]
    // [Authorize(Roles = "Admin")]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/Employee/Create")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> CreateEmployee(UploadEmployeeCommands employeeCommands,
        CancellationToken cancellation)
    {
        try
        {
            var result = await mediator.Send(employeeCommands, cancellation);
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
    [HttpGet]
    [EnableCors("CorsPolicyAny")]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/Employee/GetTable")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetTableGroup(ISender sender,
        [FromQuery] TableEmployeeQuery tableEmployeeQuery, CancellationToken cancellation)
    {
        try
        {
            var result = await mediator.Send(tableEmployeeQuery, cancellation);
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