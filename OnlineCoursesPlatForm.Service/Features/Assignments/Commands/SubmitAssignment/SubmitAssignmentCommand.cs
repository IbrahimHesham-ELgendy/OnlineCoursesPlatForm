using MediatR;
using OnlineCoursesPlatForm.Core.Common;
namespace OnlineCoursesPlatForm.Application.Features.Assignments.Commands.SubmitAssignment;
public record SubmitAssignmentCommand(Guid AssignmentId, string StudentId, string? SubmissionText, string? FileUrl) : IRequest<Result<Guid>>;
