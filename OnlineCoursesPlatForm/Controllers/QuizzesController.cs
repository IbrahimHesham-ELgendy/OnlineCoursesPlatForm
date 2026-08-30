using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnlineCoursesPlatForm.Api.Extensions;
using OnlineCoursesPlatForm.Api.Models;
using OnlineCoursesPlatForm.Application.Features.Quizzes.Commands.CreateQuiz;
using OnlineCoursesPlatForm.Application.Features.Quizzes.Commands.DeleteQuiz;
using OnlineCoursesPlatForm.Application.Features.Quizzes.Commands.SubmitQuizAttempt;
using OnlineCoursesPlatForm.Application.Features.Quizzes.Queries.GetQuizForStudent;

namespace OnlineCoursesPlatForm.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class QuizzesController : ControllerBase
    {
        private readonly IMediator _mediator;
        public QuizzesController(IMediator mediator) => _mediator = mediator;

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetForStudent(Guid id)
        {
            var result = await _mediator.Send(new GetQuizForStudentQuery(id));
            return result.Succeeded
                ? Ok(ApiResponse<object>.SuccessResponse(result.Data!))
                : NotFound(ApiResponse<object>.FailureResponse(result.Errors));
        }

        [HttpPost]
        [Authorize(Roles = "Instructor")]
        public async Task<IActionResult> Create(CreateQuizCommand command)
        {
            // Force RequestingInstructorId from token regardless of what's sent in the body.
            var safeCommand = command with { RequestingInstructorId = User.GetUserId() };
            var result = await _mediator.Send(safeCommand);
            return result.Succeeded
                ? Ok(ApiResponse<object>.SuccessResponse(result.Data!, "Quiz created."))
                : BadRequest(ApiResponse<object>.FailureResponse(result.Errors));
        }

        [HttpDelete("{id:guid}")]
        [Authorize(Roles = "Instructor")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await _mediator.Send(new DeleteQuizCommand(id, User.GetUserId()));
            return result.Succeeded
                ? Ok(ApiResponse.SuccessResponse("Quiz deleted."))
                : BadRequest(ApiResponse.FailureResponse(result.Errors));
        }

        [HttpPost("{id:guid}/attempts")]
        [Authorize(Roles = "Student")]
        public async Task<IActionResult> SubmitAttempt(Guid id, SubmitQuizAttemptRequest request)
        {
            var command = new SubmitQuizAttemptCommand(id, User.GetUserId(), request.Answers);
            var result = await _mediator.Send(command);
            return result.Succeeded
                ? Ok(ApiResponse<object>.SuccessResponse(result.Data!, "Quiz submitted."))
                : BadRequest(ApiResponse<object>.FailureResponse(result.Errors));
        }
    }

    public record SubmitQuizAttemptRequest(List<QuizAnswerInput> Answers);
}
