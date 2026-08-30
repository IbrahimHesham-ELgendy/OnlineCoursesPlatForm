using FluentValidation;
namespace OnlineCoursesPlatForm.Application.Features.Lessons.Commands.CreateLesson;
public class CreateLessonCommandValidator : AbstractValidator<CreateLessonCommand>
{
    public CreateLessonCommandValidator()
    {
        RuleFor(x => x.SectionId).NotEmpty();
        RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
        RuleFor(x => x.DurationMinutes).GreaterThan(0);
        RuleFor(x => x).Must(x => !string.IsNullOrWhiteSpace(x.Content) || !string.IsNullOrWhiteSpace(x.VideoUrl))
            .WithMessage("Lesson must have either text content or a video URL.");
    }
}
