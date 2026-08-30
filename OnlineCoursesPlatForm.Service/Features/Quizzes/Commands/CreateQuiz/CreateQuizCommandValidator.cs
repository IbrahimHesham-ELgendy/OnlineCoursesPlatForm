using FluentValidation;
namespace OnlineCoursesPlatForm.Application.Features.Quizzes.Commands.CreateQuiz;
public class CreateQuizCommandValidator : AbstractValidator<CreateQuizCommand>
{
    public CreateQuizCommandValidator()
    {
        RuleFor(x => x.SectionId).NotEmpty();
        RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
        RuleFor(x => x.PassingScorePercentage).InclusiveBetween(1, 100);
        RuleFor(x => x.Questions).NotEmpty().WithMessage("Quiz must have at least one question.");

        RuleForEach(x => x.Questions).ChildRules(question =>
        {
            question.RuleFor(q => q.Text).NotEmpty().MaximumLength(1000);
            question.RuleFor(q => q.Options).Must(o => o.Count >= 2)
                .WithMessage("Each question must have at least 2 options.");
            question.RuleFor(q => q.Options).Must(o => o.Any(x => x.IsCorrect))
                .WithMessage("Each question must have at least one correct option.");
            question.RuleFor(q => q).Must(q => q.Type != Core.Enums.QuestionType.SingleChoice || q.Options.Count(o => o.IsCorrect) == 1)
                .WithMessage("SingleChoice/TrueFalse questions must have exactly one correct option.");
            question.RuleFor(q => q).Must(q => q.Type != Core.Enums.QuestionType.TrueFalse || (q.Options.Count == 2 && q.Options.Count(o => o.IsCorrect) == 1))
                .WithMessage("TrueFalse questions must have exactly 2 options with exactly one correct.");
        });
    }
}
