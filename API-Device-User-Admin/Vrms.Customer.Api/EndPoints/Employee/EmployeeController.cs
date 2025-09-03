using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using Vrms.Customer.Application.Features.Employee.Commands.Create;
using Vrms.Customer.Application.Features.Employee.Commands.Update;
using Vrms.Customer.Application.Features.Employee.Commands.Upload;
using Vrms.Customer.Application.Features.Employee.Query.Edit;
using Vrms.Customer.Application.Features.Employee.Query.Table;
using Vrms.Customer.Application.Features.Master.Department.Commands.Create;
using Vrms.Customer.Application.Features.Master.Department.Commands.Delete;
using Vrms.Customer.Application.Features.Master.Department.Commands.Update;
using Vrms.Customer.Application.Features.Master.Department.Query.Autocomplete;
using Vrms.Customer.Application.Features.Master.Department.Query.Table;

namespace Vrms.Customer.Api.EndPoints.Employee;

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
    public async Task<IActionResult> CreateEmployee(CreateEmployeeCommands employeeCommands,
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
    
    [HttpPost]
    [EnableCors("CorsPolicyAny")]
    // [Authorize(Roles = "Admin")]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/Employee/Upload")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> UploadExcel(UploadEmployeeCommands employeeCommands,CancellationToken cancellation)
    {
        
        var result = await mediator.Send(employeeCommands, cancellation);
        if (result.IsSuccess)
            return Ok(result);
        return BadRequest(result);
    }

    //
    [HttpPost]
    [EnableCors("CorsPolicyAny")]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/Employee/editDetail")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> EditDetail(
        [FromServices] ISender sender,
        [FromForm] EditEmployeeQuery editEmployeeQuery,
        CancellationToken cancellation)
    {
        var result = await sender.Send(editEmployeeQuery, cancellation);
        return Ok(result);
    }
    //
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
    [HttpPatch]
    [EnableCors("CorsPolicyAny")]
    // [Authorize(Roles = "Admin")]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/Employee/Update")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> UpdateEmployee(UpdateEmployeeCommands updateEmployeeCommands,
        CancellationToken cancellation)
    {
        var result = await mediator.Send(updateEmployeeCommands, cancellation);
        if (result.IsSuccess)
            return Ok(result);
        return BadRequest(result);
    }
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