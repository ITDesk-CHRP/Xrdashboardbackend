using MediatR;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using Vrms.GlobalData.Application.Features.Area.Query;
using Vrms.GlobalData.Application.Features.Area.Query.Autocomplete;

namespace Vrms.GlobalData.Api.Endpoint.Area;

[Produces("application/json")]
[ApiController]
public class PincodeController(IMediator mediator, IHttpContextAccessor httpContextAccessor) : ControllerBase
{
    [HttpGet]
    [EnableCors("CorsPolicyAny")]
    [Route("api/v{version:apiVersion}/Pincode/Autocomplete")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetAutoCompletePincode(ISender sender,
        [FromQuery] AutoCompletePincodeQuery autoCompletePincodeQuery, CancellationToken cancellation)
    {
        try
        {
            var result = await mediator.Send(autoCompletePincodeQuery, cancellation);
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
    [Route("api/v{version:apiVersion}/State/Autocomplete")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetAutoCompleteState(ISender sender,
        [FromQuery] AutoCompleteStateQuery AutoCompleteStateQuery, CancellationToken cancellation)
    {
        try
        {
            var result = await mediator.Send(AutoCompleteStateQuery, cancellation);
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
    [Route("api/v{version:apiVersion}/City/Autocomplete")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetAutoCompleteCity(ISender sender,
        [FromQuery] AutoCompleteCityQuery autoCompleteCityQuery, CancellationToken cancellation)
    {
        try
        {
            var result = await mediator.Send(autoCompleteCityQuery, cancellation);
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
    [Route("api/v{version:apiVersion}/Pincode/Offline")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetOfflinePincode(ISender sender,
        [FromQuery] OfflinePincodeQuery offlinePincodeQuery, CancellationToken cancellation)
    {
        try
        {
            var result = await mediator.Send(offlinePincodeQuery, cancellation);
            return Ok(result);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }
}