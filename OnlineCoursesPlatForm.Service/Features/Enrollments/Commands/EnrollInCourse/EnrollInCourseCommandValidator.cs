using FluentValidation;
namespace OnlineCoursesPlatForm.Application.Features.Enrollments.Commands.EnrollInCourse;
public class EnrollInCourseCommandValidator : AbstractValidator<EnrollInCourseCommand>
{
    public EnrollInCourseCommandValidator()
    {
        RuleFor(x => x.StudentId).NotEmpty();
        RuleFor(x => x.CourseId).NotEmpty();
    }
}
