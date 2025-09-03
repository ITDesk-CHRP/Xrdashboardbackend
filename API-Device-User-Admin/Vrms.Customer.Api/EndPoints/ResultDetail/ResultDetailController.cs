using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using Vrms.Customer.Application.Features.ResultDetail.Commands.Create;
using Vrms.Customer.Application.Features.ResultDetail.Query.ResultDetail;

namespace Vrms.Customer.Api.EndPoints.ResultDetail;

[Produces("application/json")]
[ApiController]
public class ResultDetailController(IMediator mediator, IHttpContextAccessor httpContextAccessor) : ControllerBase
{
    [HttpPost]
    [EnableCors("CorsPolicyAny")]
    // [Authorize(Roles = "Admin")]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/Result/Create")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> CreateDepartment(CreateResultDetailCommands createResultDetailCommands,
        CancellationToken cancellation)
    {
        try
        {
            var result = await mediator.Send(createResultDetailCommands, cancellation);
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
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/Result/Detail")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> EditDetail(
        [FromServices] ISender sender,
        [FromForm] ResultDetailQuery resultDetailQuery,
        CancellationToken cancellation)
    {
        var result = await sender.Send(resultDetailQuery, cancellation);
        return Ok(result);
    }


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
    // [HttpGet]
    // [EnableCors("CorsPolicyAny")]
    // [ApiVersion("1.0")]
    // [Route("api/v{version:apiVersion}/Department/GetTable")]
    // [ProducesResponseType(StatusCodes.Status200OK)]
    // public async Task<IActionResult> GetTableGroup(ISender sender,
    //     [FromQuery] TableDepartmentQuery tableDepartmentQuery, CancellationToken cancellation)
    // {
    //     var result = await mediator.Send(tableDepartmentQuery, cancellation);
    //     return Ok(result);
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