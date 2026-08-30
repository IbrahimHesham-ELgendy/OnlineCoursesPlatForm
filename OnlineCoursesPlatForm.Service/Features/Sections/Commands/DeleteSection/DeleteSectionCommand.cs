using MediatR;
using OnlineCoursesPlatForm.Core.Common;
namespace OnlineCoursesPlatForm.Application.Features.Sections.Commands.DeleteSection;
public record DeleteSectionCommand(Guid SectionId, string RequestingInstructorId) : IRequest<Result>;
