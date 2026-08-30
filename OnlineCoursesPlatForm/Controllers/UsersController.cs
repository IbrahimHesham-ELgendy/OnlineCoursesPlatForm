using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnlineCoursesPlatForm.Api.Models;
using OnlineCoursesPlatForm.Application.Features.Users.Commands.SetUserActiveStatus;
using OnlineCoursesPlatForm.Application.Features.Users.Queries.GetInstructors;
using OnlineCoursesPlatForm.Application.Features.Users.Queries.GetUsers;

namespace OnlineCoursesPlatForm.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly IMediator _mediator;
        public UsersController(IMediator mediator) => _mediator = mediator;

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAll()
        {
            var result = await _mediator.Send(new GetUsersQuery());
            return Ok(ApiResponse<object>.SuccessResponse(result.Data!));
        }

        [HttpGet("instructors")]
        [AllowAnonymous]
        public async Task<IActionResult> GetInstructors()
        {
            var result = await _mediator.Send(new GetInstructorsQuery());
            return Ok(ApiResponse<object>.SuccessResponse(result.Data!));
        }

        [HttpPut("{id}/active-status")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> SetActiveStatus(string id, [FromBody] bool isActive)
        {
            var result = await _mediator.Send(new SetUserActiveStatusCommand(id, isActive));
            return result.Succeeded
                ? Ok(ApiResponse.SuccessResponse("User status updated."))
                : BadRequest(ApiResponse.FailureResponse(result.Errors));
        }
    }
}
