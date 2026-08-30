using MediatR;
using Microsoft.AspNetCore.Mvc;
using OnlineCoursesPlatForm.Api.Models;
using OnlineCoursesPlatForm.Application.Features.Auth.Commands.Login;
using OnlineCoursesPlatForm.Application.Features.Auth.Commands.Register;

namespace OnlineCoursesPlatForm.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IMediator _mediator;
        public AuthController(IMediator mediator) => _mediator = mediator;

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterCommand command)
        {
            var result = await _mediator.Send(command);
            return result.Succeeded
                ? Ok(ApiResponse<object>.SuccessResponse(result.Data!, "Registered successfully."))
                : BadRequest(ApiResponse<object>.FailureResponse(result.Errors));
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginCommand command)
        {
            var result = await _mediator.Send(command);
            return result.Succeeded
                ? Ok(ApiResponse<object>.SuccessResponse(result.Data!, "Login successful."))
                : Unauthorized(ApiResponse<object>.FailureResponse(result.Errors));
        }
    }
}