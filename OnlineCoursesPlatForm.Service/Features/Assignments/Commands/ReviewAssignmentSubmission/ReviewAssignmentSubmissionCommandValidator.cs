using FluentValidation;
namespace OnlineCoursesPlatForm.Application.Features.Assignments.Commands.ReviewAssignmentSubmission;
public class ReviewAssignmentSubmissionCommandValidator : AbstractValidator<ReviewAssignmentSubmissionCommand>
{
    public ReviewAssignmentSubmissionCommandValidator()
    {
        RuleFor(x => x.SubmissionId).NotEmpty();
        RuleFor(x => x.Grade).InclusiveBetween(0, 100);
    }
}
