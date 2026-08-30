using MediatR;
using OnlineCoursesPlatForm.Core.Common;
namespace OnlineCoursesPlatForm.Application.Features.Assignments.Commands.ReviewAssignmentSubmission;
public record ReviewAssignmentSubmissionCommand(Guid SubmissionId, int Grade, string? Feedback, string RequestingInstructorId) : IRequest<Result>;
