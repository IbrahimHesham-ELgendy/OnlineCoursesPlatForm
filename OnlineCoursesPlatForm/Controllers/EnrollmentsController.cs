using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnlineCoursesPlatForm.Api.Extensions;
using OnlineCoursesPlatForm.Api.Models;
using OnlineCoursesPlatForm.Application.Features.Enrollments.Commands.EnrollInCourse;
using OnlineCoursesPlatForm.Application.Features.Enrollments.Commands.MarkLessonComplete;
using OnlineCoursesPlatForm.Application.Features.Enrollments.Queries.GetMyEnrollments;

namespace OnlineCoursesPlatForm.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Student")]
    public class EnrollmentsController : ControllerBase
    {
        private readonly IMediator _mediator;
        public EnrollmentsController(IMediator mediator) => _mediator = mediator;

        [HttpGet("my")]
        public async Task<IActionResult> GetMyEnrollments()
        {
            var result = await _mediator.Send(new GetMyEnrollmentsQuery(User.GetUserId()));
            return Ok(ApiResponse<object>.SuccessResponse(result.Data!));
        }

        [HttpPost]
        public async Task<IActionResult> Enroll(EnrollRequest request)
        {
            var result = await _mediator.Send(new EnrollInCourseCommand(User.GetUserId(), request.CourseId));
            return result.Succeeded
                ? Ok(ApiResponse<object>.SuccessResponse(result.Data!, "Enrolled successfully."))
                : BadRequest(ApiResponse<object>.FailureResponse(result.Errors));
        }

        [HttpPut("lessons/{lessonId:guid}/complete")]
        public async Task<IActionResult> MarkLessonComplete(Guid lessonId)
        {
            var result = await _mediator.Send(new MarkLessonCompleteCommand(User.GetUserId(), lessonId));
            return result.Succeeded
                ? Ok(ApiResponse.SuccessResponse("Lesson marked as complete."))
                : BadRequest(ApiResponse.FailureResponse(result.Errors));
        }
    }

    public record EnrollRequest(Guid CourseId);
}
