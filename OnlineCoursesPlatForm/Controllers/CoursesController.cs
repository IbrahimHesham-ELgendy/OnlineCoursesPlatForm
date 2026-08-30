using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnlineCoursesPlatForm.Api.Extensions;
using OnlineCoursesPlatForm.Api.Models;
using OnlineCoursesPlatForm.Application.Features.Courses.Commands.CreateCourse;
using OnlineCoursesPlatForm.Application.Features.Courses.Commands.DeleteCourse;
using OnlineCoursesPlatForm.Application.Features.Courses.Commands.PublishCourse;
using OnlineCoursesPlatForm.Application.Features.Courses.Commands.UpdateCourse;
using OnlineCoursesPlatForm.Application.Features.Courses.Queries.GetCourseById;
using OnlineCoursesPlatForm.Application.Features.Courses.Queries.GetCourses;
using OnlineCoursesPlatForm.Application.Features.Courses.Queries.GetCoursesByInstructor;
using OnlineCoursesPlatForm.Core.Enums;

namespace OnlineCoursesPlatForm.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CoursesController : ControllerBase
    {
        private readonly IMediator _mediator;
        public CoursesController(IMediator mediator) => _mediator = mediator;

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetAll([FromQuery] Guid? categoryId, [FromQuery] CourseLevel? level, [FromQuery] string? search)
        {
            var result = await _mediator.Send(new GetCoursesQuery(categoryId, level, search));
            return Ok(ApiResponse<object>.SuccessResponse(result.Data!));
        }

        [HttpGet("{id:guid}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetById(Guid id)
        {
            var result = await _mediator.Send(new GetCourseByIdQuery(id));
            return result.Succeeded
                ? Ok(ApiResponse<object>.SuccessResponse(result.Data!))
                : NotFound(ApiResponse<object>.FailureResponse(result.Errors));
        }

        [HttpGet("my-courses")]
        [Authorize(Roles = "Instructor")]
        public async Task<IActionResult> GetMyCourses()
        {
            var result = await _mediator.Send(new GetCoursesByInstructorQuery(User.GetUserId()));
            return Ok(ApiResponse<object>.SuccessResponse(result.Data!));
        }

        [HttpPost]
        [Authorize(Roles = "Instructor")]
        public async Task<IActionResult> Create(CreateCourseRequest request)
        {
            var command = new CreateCourseCommand(
                request.Title, request.Description, request.ThumbnailUrl,
                request.Language, request.Level, request.CategoryId, User.GetUserId());

            var result = await _mediator.Send(command);
            return result.Succeeded
                ? CreatedAtAction(nameof(GetById), new { id = result.Data }, ApiResponse<object>.SuccessResponse(result.Data!))
                : BadRequest(ApiResponse<object>.FailureResponse(result.Errors));
        }

        [HttpPut("{id:guid}")]
        [Authorize(Roles = "Instructor")]
        public async Task<IActionResult> Update(Guid id, UpdateCourseRequest request)
        {
            var command = new UpdateCourseCommand(
                id, request.Title, request.Description, request.ThumbnailUrl,
                request.Language, request.Level, request.CategoryId, User.GetUserId());

            var result = await _mediator.Send(command);
            return result.Succeeded
                ? Ok(ApiResponse.SuccessResponse("Course updated."))
                : BadRequest(ApiResponse.FailureResponse(result.Errors));
        }

        [HttpPut("{id:guid}/publish")]
        [Authorize(Roles = "Instructor")]
        public async Task<IActionResult> Publish(Guid id)
        {
            var result = await _mediator.Send(new PublishCourseCommand(id, User.GetUserId()));
            return result.Succeeded
                ? Ok(ApiResponse.SuccessResponse("Course published."))
                : BadRequest(ApiResponse.FailureResponse(result.Errors));
        }

        [HttpDelete("{id:guid}")]
        [Authorize(Roles = "Instructor")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await _mediator.Send(new DeleteCourseCommand(id, User.GetUserId()));
            return result.Succeeded
                ? Ok(ApiResponse.SuccessResponse("Course deleted."))
                : BadRequest(ApiResponse.FailureResponse(result.Errors));
        }
    }

    public record CreateCourseRequest(string Title, string? Description, string? ThumbnailUrl, string? Language, CourseLevel Level, Guid CategoryId);
    public record UpdateCourseRequest(string Title, string? Description, string? ThumbnailUrl, string? Language, CourseLevel Level, Guid CategoryId);
}
