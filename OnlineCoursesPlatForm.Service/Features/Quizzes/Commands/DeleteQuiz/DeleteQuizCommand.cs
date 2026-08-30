using MediatR;
using OnlineCoursesPlatForm.Core.Common;
namespace OnlineCoursesPlatForm.Application.Features.Quizzes.Commands.DeleteQuiz;
public record DeleteQuizCommand(Guid QuizId, string RequestingInstructorId) : IRequest<Result>;
