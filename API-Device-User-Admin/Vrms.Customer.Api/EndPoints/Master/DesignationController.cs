using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using Vrms.Customer.Application.Features.Master.Designation.Commands.Create;
using Vrms.Customer.Application.Features.Master.Designation.Commands.Delete;
using Vrms.Customer.Application.Features.Master.Designation.Commands.Update;
using Vrms.Customer.Application.Features.Master.Designation.Commands.Upload;
using Vrms.Customer.Application.Features.Master.Designation.Query.Autocomplete;
using Vrms.Customer.Application.Features.Master.Designation.Query.Table;

namespace Vrms.Customer.Api.EndPoints.Master;

[Produces("application/json")]
[ApiController]
public class DesignationController(IMediator mediator) : ControllerBase
{
    [HttpPost]
    [EnableCors("CorsPolicyAny")]
    // [Authorize(Roles = "Admin")]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/Designation/Create")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> CreateDesignation(CreateDesignationCommands designationRequest,
        CancellationToken cancellation)
    {
        try
        {
            var result = await mediator.Send(designationRequest, cancellation);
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
    [Route("api/v{version:apiVersion}/Designation/GetAutoComplete")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAutoCompleteCategory(ISender sender,
        [FromQuery] AutoCompleteDesignationQuery autoCompleteDesignationQuery,
        CancellationToken cancellation)
    {
        try
        {
            var result = await mediator.Send(autoCompleteDesignationQuery, cancellation);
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
    [Route("api/v{version:apiVersion}/Designation/GetTable")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetTableGroup(ISender sender,
        [FromQuery] TableDesignationQuery tableDesignationQuery, CancellationToken cancellation)
    {
        var result = await mediator.Send(tableDesignationQuery, cancellation);
        return Ok(result);
    }

    [HttpPatch]
    [EnableCors("CorsPolicyAny")]
    // [Authorize(Roles = "Admin")]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/Designation/Update")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> UpdateGroup(UpdateDesignationCommands updateDesignationCommands,
        CancellationToken cancellation)
    {
        var result = await mediator.Send(updateDesignationCommands, cancellation);
        if (result.IsSuccess)
            return Ok(result);
        return BadRequest(result);
    }

    [HttpDelete]
    [EnableCors("CorsPolicyAny")]
    // [Authorize(Roles = "Admin")]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/Designation/Delete")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> DeleteGroup(DeleteDesignationCommands deleteDesignationCommands,
        CancellationToken cancellation)
    {
        var result = await mediator.Send(deleteDesignationCommands, cancellation);
        if (result.IsSuccess)
            return Ok(result);
        return BadRequest(result);
    }
    
    [HttpPost]
    [EnableCors("CorsPolicyAny")]
    // [Authorize(Roles = "Admin")]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/Designation/Upload")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> UploadDesignation(UploadDesignationCommands designationRequest,
        CancellationToken cancellation)
    {
        try
        {
            var result = await mediator.Send(designationRequest, cancellation);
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
    
}