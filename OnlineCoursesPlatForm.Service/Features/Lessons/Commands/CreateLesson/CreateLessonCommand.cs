using MediatR;
using OnlineCoursesPlatForm.Core.Common;
namespace OnlineCoursesPlatForm.Application.Features.Lessons.Commands.CreateLesson;
public record CreateLessonCommand(
    Guid SectionId,
    string Title,
    string? Content,
    string? VideoUrl,
    int DurationMinutes,
    string RequestingInstructorId) : IRequest<Result<Guid>>;
