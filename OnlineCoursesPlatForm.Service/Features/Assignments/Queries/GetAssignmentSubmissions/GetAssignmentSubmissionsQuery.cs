using MediatR;
using OnlineCoursesPlatForm.Application.DTO.Assignment;
using OnlineCoursesPlatForm.Core.Common;
namespace OnlineCoursesPlatForm.Application.Features.Assignments.Queries.GetAssignmentSubmissions;
public record GetAssignmentSubmissionsQuery(Guid AssignmentId) : IRequest<Result<List<AssignmentSubmissionDto>>>;
