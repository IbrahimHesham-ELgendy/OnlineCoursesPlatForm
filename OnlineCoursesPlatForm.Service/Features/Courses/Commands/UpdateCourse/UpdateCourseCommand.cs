using MediatR;
using OnlineCoursesPlatForm.Core.Common;
using OnlineCoursesPlatForm.Core.Enums;
namespace OnlineCoursesPlatForm.Application.Features.Courses.Commands.UpdateCourse;
public record UpdateCourseCommand(
    Guid Id,
    string Title,
    string? Description,
    string? ThumbnailUrl,
    string? Language,
    CourseLevel Level,
    Guid CategoryId,
    string RequestingInstructorId) : IRequest<Result>;
