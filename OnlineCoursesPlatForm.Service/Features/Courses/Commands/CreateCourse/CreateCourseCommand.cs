using MediatR;
using OnlineCoursesPlatForm.Core.Common;
using OnlineCoursesPlatForm.Core.Enums;
namespace OnlineCoursesPlatForm.Application.Features.Courses.Commands.CreateCourse;
public record CreateCourseCommand(
    string Title,
    string? Description,
    string? ThumbnailUrl,
    string? Language,
    CourseLevel Level,
    Guid CategoryId,
    string InstructorId) : IRequest<Result<Guid>>;
