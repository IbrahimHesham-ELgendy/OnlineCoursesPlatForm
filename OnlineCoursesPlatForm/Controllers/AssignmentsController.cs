using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnlineCoursesPlatForm.Api.Extensions;
using OnlineCoursesPlatForm.Api.Models;
using OnlineCoursesPlatForm.Application.Features.Assignments.Commands.CreateAssignment;
using OnlineCoursesPlatForm.Application.Features.Assignments.Commands.ReviewAssignmentSubmission;
using OnlineCoursesPlatForm.Application.Features.Assignments.Commands.SubmitAssignment;
using OnlineCoursesPlatForm.Application.Features.Assignments.Queries.GetAssignmentSubmissions;

namespace OnlineCoursesPlatForm.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class AssignmentsController : ControllerBase
    {
        private readonly IMediator _mediator;
        public AssignmentsController(IMediator mediator) => _mediator = mediator;

        [HttpPost]
        [Authorize(Roles = "Instructor")]
        public async Task<IActionResult> Create(CreateAssignmentRequest request)
        {
            var command = new CreateAssignmentCommand(request.SectionId, request.Title, request.Description, User.GetUserId());
            var result = await _mediator.Send(command);
            return result.Succeeded
                ? Ok(ApiResponse<object>.SuccessResponse(result.Data!, "Assignment created."))
                : BadRequest(ApiResponse<object>.FailureResponse(result.Errors));
        }

        [HttpGet("{id:guid}/submissions")]
        [Authorize(Roles = "Instructor")]
        public async Task<IActionResult> GetSubmissions(Guid id)
        {
            var result = await _mediator.Send(new GetAssignmentSubmissionsQuery(id));
            return Ok(ApiResponse<object>.SuccessResponse(result.Data!));
        }

        [HttpPost("{id:guid}/submissions")]
        [Authorize(Roles = "Student")]
        public async Task<IActionResult> Submit(Guid id, SubmitAssignmentRequest request)
        {
            var command = new SubmitAssignmentCommand(id, User.GetUserId(), request.SubmissionText, request.FileUrl);
            var result = await _mediator.Send(command);
            return result.Succeeded
                ? Ok(ApiResponse<object>.SuccessResponse(result.Data!, "Assignment submitted."))
                : BadRequest(ApiResponse<object>.FailureResponse(result.Errors));
        }

        [HttpPut("submissions/{submissionId:guid}/review")]
        [Authorize(Roles = "Instructor")]
        public async Task<IActionResult> Review(Guid submissionId, ReviewSubmissionRequest request)
        {
            var command = new ReviewAssignmentSubmissionCommand(submissionId, request.Grade, request.Feedback, User.GetUserId());
            var result = await _mediator.Send(command);
            return result.Succeeded
                ? Ok(ApiResponse.SuccessResponse("Submission reviewed."))
                : BadRequest(ApiResponse.FailureResponse(result.Errors));
        }
    }

    public record CreateAssignmentRequest(Guid SectionId, string Title, string? Description);
    public record SubmitAssignmentRequest(string? SubmissionText, string? FileUrl);
    public record ReviewSubmissionRequest(int Grade, string? Feedback);
}
