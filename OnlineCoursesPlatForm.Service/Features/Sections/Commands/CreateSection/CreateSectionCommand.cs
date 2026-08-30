using MediatR;
using OnlineCoursesPlatForm.Core.Common;
namespace OnlineCoursesPlatForm.Application.Features.Sections.Commands.CreateSection;
public record CreateSectionCommand(Guid CourseId, string Title, string RequestingInstructorId) : IRequest<Result<Guid>>;
