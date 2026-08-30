using FluentValidation;
namespace OnlineCoursesPlatForm.Application.Features.Quizzes.Commands.SubmitQuizAttempt;
public class SubmitQuizAttemptCommandValidator : AbstractValidator<SubmitQuizAttemptCommand>
{
    public SubmitQuizAttemptCommandValidator()
    {
        RuleFor(x => x.QuizId).NotEmpty();
        RuleFor(x => x.StudentId).NotEmpty();
        RuleFor(x => x.Answers).NotEmpty();
    }
}
