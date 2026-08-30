using MediatR;
using OnlineCoursesPlatForm.Core.Common;
namespace OnlineCoursesPlatForm.Application.Features.Assignments.Commands.CreateAssignment;
public record CreateAssignmentCommand(Guid SectionId, string Title, string? Description, string RequestingInstructorId) : IRequest<Result<Guid>>;
