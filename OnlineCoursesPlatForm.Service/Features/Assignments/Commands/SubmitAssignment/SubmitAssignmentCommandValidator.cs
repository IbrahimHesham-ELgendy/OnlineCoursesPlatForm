using FluentValidation;
namespace OnlineCoursesPlatForm.Application.Features.Assignments.Commands.SubmitAssignment;
public class SubmitAssignmentCommandValidator : AbstractValidator<SubmitAssignmentCommand>
{
    public SubmitAssignmentCommandValidator()
    {
        RuleFor(x => x.AssignmentId).NotEmpty();
        RuleFor(x => x.StudentId).NotEmpty();
        RuleFor(x => x).Must(x => !string.IsNullOrWhiteSpace(x.SubmissionText) || !string.IsNullOrWhiteSpace(x.FileUrl))
            .WithMessage("Submission must include either text or a file.");
    }
}
