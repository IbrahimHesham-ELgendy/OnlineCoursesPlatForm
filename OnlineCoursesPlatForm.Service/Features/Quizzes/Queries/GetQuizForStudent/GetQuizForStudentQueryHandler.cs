using MediatR;
using OnlineCoursesPlatForm.Application.DTO.Quiz;
using OnlineCoursesPlatForm.Core.Common;
using OnlineCoursesPlatForm.Core.Interfaces;
namespace OnlineCoursesPlatForm.Application.Features.Quizzes.Queries.GetQuizForStudent;
public class GetQuizForStudentQueryHandler : IRequestHandler<GetQuizForStudentQuery, Result<QuizForStudentDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    public GetQuizForStudentQueryHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<Result<QuizForStudentDto>> Handle(GetQuizForStudentQuery request, CancellationToken cancellationToken)
    {
        var quiz = await _unitOfWork.Quizzes.GetWithQuestionsAsync(request.QuizId);
        if (quiz is null) return Result<QuizForStudentDto>.Failure("Quiz not found.");

        // Mapped manually (not via AutoMapper) to guarantee IsCorrect is never exposed to students.
        var dto = new QuizForStudentDto
        {
            Id = quiz.Id,
            Title = quiz.Title,
            PassingScorePercentage = quiz.PassingScorePercentage,
            Questions = quiz.Questions.Select(q => new QuizQuestionForStudentDto
            {
                Id = q.Id,
                Text = q.Text,
                Type = q.Type.ToString(),
                Options = q.Options.Select(o => new QuizOptionForStudentDto { Id = o.Id, Text = o.Text }).ToList()
            }).ToList()
        };

        return Result<QuizForStudentDto>.Success(dto);
    }
}
