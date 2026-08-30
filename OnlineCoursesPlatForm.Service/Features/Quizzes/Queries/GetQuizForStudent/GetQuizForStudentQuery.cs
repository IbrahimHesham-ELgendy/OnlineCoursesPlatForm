using MediatR;
using OnlineCoursesPlatForm.Application.DTO.Quiz;
using OnlineCoursesPlatForm.Core.Common;
namespace OnlineCoursesPlatForm.Application.Features.Quizzes.Queries.GetQuizForStudent;
public record GetQuizForStudentQuery(Guid QuizId) : IRequest<Result<QuizForStudentDto>>;
