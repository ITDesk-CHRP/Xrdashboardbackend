// using Asp.Versioning;
// using MediatR;
// using Microsoft.AspNetCore.Cors;
// using Microsoft.AspNetCore.Mvc;
//
// namespace Vrms.Licence.Api.Endpoint.User;
//
// [Produces("application/json")]
// [ApiController]
// public class UserController(IMediator mediator, IHttpContextAccessor httpContextAccessor) : ControllerBase
// {
//     [HttpPost]
//     [EnableCors("CorsPolicyAny")]
//     // [Authorize(Roles = "Admin")]
//     [ApiVersion("1.0")]
//     [Route("api/v{version:apiVersion}/Identity/User/Register")]
//     [ProducesResponseType(StatusCodes.Status200OK)]
//     public async Task<IActionResult> UserRegistration(RegistrationRequestCommands registrationRequest,
//         CancellationToken cancellation)
//     {
//         var result = await mediator.Send(registrationRequest, cancellation);
//         if (result.IsSuccess)
//             return Ok(result);
//         return NotFound(new Result("NOT_FOUND", "Low",
//             [new ResponseDetails { Code = "NOT_FOUND", Message = "No categories found." }]));
//     }
//
//     [HttpPost]
//     [EnableCors("CorsPolicyAny")]
//     // [Authorize(Roles = "Admin")]
//     [ApiVersion("1.0")]
//     [Route("api/v{version:apiVersion}/Identity/User/ForgotPassword")]
//     [ProducesResponseType(StatusCodes.Status200OK)]
//     public async Task<IActionResult> UserRegistration(ForgotPasswordRequestCommand passwordRequestCommand,
//         CancellationToken cancellation)
//     {
//         var result = await mediator.Send(passwordRequestCommand, cancellation);
//         if (result.IsSuccess)
//             return Ok(result);
//         return NotFound(new Result("NOT_FOUND", "Low",
//             [new ResponseDetails { Code = "NOT_FOUND", Message = "No categories found." }]));
//     }
//
//     [HttpPost]
//     [EnableCors("CorsPolicyAny")]
//     // [Authorize(Roles = "Admin")]
//     [ApiVersion("1.0")]
//     [Route("api/v{version:apiVersion}/Identity/User/Login")]
//     [ProducesResponseType(StatusCodes.Status200OK)]
//     public async Task<IActionResult> UserLogin(UserLoginQuery userLoginQuery,
//         CancellationToken cancellation)
//     {
//         try
//         {
//             var result = await mediator.Send(userLoginQuery, cancellation);
//             // if (result.IsSuccess)
//             return Ok(result);
//         }
//         catch (Exception e)
//         {
//             Console.WriteLine(e);
//             throw;
//         }
//
//         // return NotFound(new Result("NOT_FOUND", "Low",
//         //     [new ResponseDetails { Code = "NOT_FOUND", Message = "No categories found." }]));
//     }
//     // [HttpGet]
//     // [EnableCors("CorsPolicyAny")]
//     // [ApiVersion("1.0")]
//     // [Route("api/v{version:apiVersion}/AllServiceStopQuery")]
//     // [ProducesResponseType(StatusCodes.Status200OK)]
//     // public async Task<IActionResult> GetServiceStopQuery(CancellationToken cancellation)
//     // {
//     //     var fullHost = httpContextAccessor.HttpContext?.Request.Host.Host;
//     //
//     //     // Assuming your main domain is 'avanyacrm.com'
//     //     var mainDomain = "localhost";
//     //
//     //     // Extract the subdomain (axis in axis.avanyacrm.com)
//     //     var subdomain = fullHost.Replace($".{mainDomain}", "");
//     //
//     //     if (subdomain != fullHost) // Valid subdomain exists
//     //     {
//     //         return Ok(new { Subdomain = subdomain, Message = $"Welcome, {subdomain}!" });
//     //     }
//     //     else
//     //     {
//     //         return BadRequest(new { Message = "No valid subdomain found." });
//     //     }
//     // }
// }