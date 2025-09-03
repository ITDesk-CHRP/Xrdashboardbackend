using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using Vrms.Customer.Application.Features.User.Query.Login;

namespace Vrms.Customer.Api.EndPoints.User;

[Produces("application/json")]
[ApiController]
public class UserController(IMediator mediator, IHttpContextAccessor httpContextAccessor) : ControllerBase
{
   

    [HttpPost]
    [EnableCors("CorsPolicyAny")]
    // [Authorize(Roles = "Admin")]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/Identity/User/Login")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> UserLogin(UserLoginQuery userLoginQuery,
        CancellationToken cancellation)
    {
        try
        {
            var result = await mediator.Send(userLoginQuery, cancellation);
            // if (result.IsSuccess)
            return Ok(result);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }

        // return NotFound(new Result("NOT_FOUND", "Low",
        //     [new ResponseDetails { Code = "NOT_FOUND", Message = "No categories found." }]));
    }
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