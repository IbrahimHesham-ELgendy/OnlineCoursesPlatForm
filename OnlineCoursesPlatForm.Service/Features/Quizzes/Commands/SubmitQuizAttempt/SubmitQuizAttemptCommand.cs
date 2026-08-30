using MediatR;
using OnlineCoursesPlatForm.Application.DTO.Quiz;
using OnlineCoursesPlatForm.Core.Common;
namespace OnlineCoursesPlatForm.Application.Features.Quizzes.Commands.SubmitQuizAttempt;

public record SubmitQuizAttemptCommand(
    Guid QuizId,
    string StudentId,
    List<QuizAnswerInput> Answers) : IRequest<Result<QuizAttemptResultDto>>;

public record QuizAnswerInput(Guid QuestionId, List<Guid> SelectedOptionIds);
