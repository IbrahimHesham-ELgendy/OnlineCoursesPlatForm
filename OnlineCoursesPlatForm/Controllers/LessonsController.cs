using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnlineCoursesPlatForm.Api.Extensions;
using OnlineCoursesPlatForm.Api.Models;
using OnlineCoursesPlatForm.Application.Features.Lessons.Commands.CreateLesson;
using OnlineCoursesPlatForm.Application.Features.Lessons.Commands.DeleteLesson;

namespace OnlineCoursesPlatForm.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Instructor")]
    public class LessonsController : ControllerBase
    {
        private readonly IMediator _mediator;
        public LessonsController(IMediator mediator) => _mediator = mediator;

        [HttpPost]
        public async Task<IActionResult> Create(CreateLessonRequest request)
        {
            var command = new CreateLessonCommand(
                request.SectionId, request.Title, request.Content,
                request.VideoUrl, request.DurationMinutes, User.GetUserId());

            var result = await _mediator.Send(command);
            return result.Succeeded
                ? Ok(ApiResponse<object>.SuccessResponse(result.Data!, "Lesson created."))
                : BadRequest(ApiResponse<object>.FailureResponse(result.Errors));
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await _mediator.Send(new DeleteLessonCommand(id, User.GetUserId()));
            return result.Succeeded
                ? Ok(ApiResponse.SuccessResponse("Lesson deleted."))
                : BadRequest(ApiResponse.FailureResponse(result.Errors));
        }
    }

    public record CreateLessonRequest(Guid SectionId, string Title, string? Content, string? VideoUrl, int DurationMinutes);
}
