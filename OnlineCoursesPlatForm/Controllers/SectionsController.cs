using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnlineCoursesPlatForm.Api.Extensions;
using OnlineCoursesPlatForm.Api.Models;
using OnlineCoursesPlatForm.Application.Features.Sections.Commands.CreateSection;
using OnlineCoursesPlatForm.Application.Features.Sections.Commands.DeleteSection;

namespace OnlineCoursesPlatForm.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Instructor")]
    public class SectionsController : ControllerBase
    {
        private readonly IMediator _mediator;
        public SectionsController(IMediator mediator) => _mediator = mediator;

        [HttpPost]
        public async Task<IActionResult> Create(CreateSectionRequest request)
        {
            var result = await _mediator.Send(new CreateSectionCommand(request.CourseId, request.Title, User.GetUserId()));
            return result.Succeeded
                ? Ok(ApiResponse<object>.SuccessResponse(result.Data!, "Section created."))
                : BadRequest(ApiResponse<object>.FailureResponse(result.Errors));
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await _mediator.Send(new DeleteSectionCommand(id, User.GetUserId()));
            return result.Succeeded
                ? Ok(ApiResponse.SuccessResponse("Section deleted."))
                : BadRequest(ApiResponse.FailureResponse(result.Errors));
        }
    }

    public record CreateSectionRequest(Guid CourseId, string Title);
}
