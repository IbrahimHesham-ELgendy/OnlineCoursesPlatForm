using MediatR;
using Microsoft.EntityFrameworkCore;
using OnlineCoursesPlatForm.Core.Common;
using OnlineCoursesPlatForm.Core.Enums;
using OnlineCoursesPlatForm.Core.Interfaces;
namespace OnlineCoursesPlatForm.Application.Features.Assignments.Commands.ReviewAssignmentSubmission;
public class ReviewAssignmentSubmissionCommandHandler : IRequestHandler<ReviewAssignmentSubmissionCommand, Result>
{
    private readonly IUnitOfWork _unitOfWork;
    public ReviewAssignmentSubmissionCommandHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<Result> Handle(ReviewAssignmentSubmissionCommand request, CancellationToken cancellationToken)
    {
        var submission = await _unitOfWork.AssignmentSubmissions.Query()
            .Include(s => s.Assignment).ThenInclude(a => a.Section).ThenInclude(sec => sec.Course)
            .FirstOrDefaultAsync(s => s.Id == request.SubmissionId, cancellationToken);

        if (submission is null) return Result.Failure("Submission not found.");
        if (submission.Assignment.Section.Course.InstructorId != request.RequestingInstructorId)
            return Result.Failure("You are not allowed to review this submission.");

        submission.Grade = request.Grade;
        submission.Feedback = request.Feedback;
        submission.Status = SubmissionStatus.Reviewed;
        submission.ReviewedAt = DateTime.UtcNow;

        _unitOfWork.AssignmentSubmissions.Update(submission);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
