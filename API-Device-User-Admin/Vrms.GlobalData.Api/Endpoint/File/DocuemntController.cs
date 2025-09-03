using MediatR;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using Vrms.GlobalData.Application.Features.File.Query.Autocomplete;

namespace Vrms.GlobalData.Api.Endpoint.File;

[Produces("application/json")]
[ApiController]
public class DocuemntController(IMediator mediator, IHttpContextAccessor httpContextAccessor) : ControllerBase
{
    [HttpGet]
    [EnableCors("CorsPolicyAny")]
    [Route("api/v{version:apiVersion}/Document/DocumentType/Autocomplete")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetAutoCompletePincode(ISender sender,
        [FromQuery] AutoCompleteDocumentTypeQuery autoCompleteDocumentTypeQuery, CancellationToken cancellation)
    {
        try
        {
            var result = await mediator.Send(autoCompleteDocumentTypeQuery, cancellation);
            return Ok(result);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }
}