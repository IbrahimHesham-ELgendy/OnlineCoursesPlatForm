using MediatR;
using OnlineCoursesPlatForm.Application.DTO.Quiz;
using OnlineCoursesPlatForm.Core.Common;
using OnlineCoursesPlatForm.Core.Entities;
using OnlineCoursesPlatForm.Core.Interfaces;
namespace OnlineCoursesPlatForm.Application.Features.Quizzes.Commands.SubmitQuizAttempt;
public class SubmitQuizAttemptCommandHandler : IRequestHandler<SubmitQuizAttemptCommand, Result<QuizAttemptResultDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    public SubmitQuizAttemptCommandHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<Result<QuizAttemptResultDto>> Handle(SubmitQuizAttemptCommand request, CancellationToken cancellationToken)
    {
        var quiz = await _unitOfWork.Quizzes.GetWithQuestionsAsync(request.QuizId);
        if (quiz is null) return Result<QuizAttemptResultDto>.Failure("Quiz not found.");

        var attempt = new QuizAttempt
        {
            QuizId = quiz.Id,
            StudentId = request.StudentId,
            AttemptedAt = DateTime.UtcNow
        };

        var correctQuestionsCount = 0;

        foreach (var question in quiz.Questions)
        {
            var submittedAnswer = request.Answers.FirstOrDefault(a => a.QuestionId == question.Id);
            var selectedOptionIds = submittedAnswer?.SelectedOptionIds ?? new List<Guid>();
            var correctOptionIds = question.Options.Where(o => o.IsCorrect).Select(o => o.Id).ToHashSet();

            var isQuestionFullyCorrect =
                selectedOptionIds.Count > 0 &&
                correctOptionIds.SetEquals(selectedOptionIds);

            if (isQuestionFullyCorrect) correctQuestionsCount++;

            foreach (var optionId in selectedOptionIds)
            {
                var option = question.Options.FirstOrDefault(o => o.Id == optionId);
                if (option is null) continue; // ignore option ids that don't belong to this question.

                attempt.Answers.Add(new QuizAttemptAnswer
                {
                    QuestionId = question.Id,
                    SelectedOptionId = optionId,
                    IsCorrect = option.IsCorrect
                });
            }
        }

        var totalQuestions = quiz.Questions.Count;
        var scorePercentage = totalQuestions == 0 ? 0 : Math.Round((decimal)correctQuestionsCount / totalQuestions * 100, 2);
        attempt.ScorePercentage = scorePercentage;
        attempt.IsPassed = scorePercentage >= quiz.PassingScorePercentage;

        await _unitOfWork.QuizAttempts.AddAsync(attempt);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<QuizAttemptResultDto>.Success(new QuizAttemptResultDto
        {
            Id = attempt.Id,
            ScorePercentage = attempt.ScorePercentage,
            IsPassed = attempt.IsPassed,
            CorrectQuestionsCount = correctQuestionsCount,
            TotalQuestionsCount = totalQuestions,
            AttemptedAt = attempt.AttemptedAt
        });
    }
}
