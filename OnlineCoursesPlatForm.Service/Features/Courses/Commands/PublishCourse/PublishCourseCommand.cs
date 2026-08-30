using MediatR;
using OnlineCoursesPlatForm.Core.Common;
namespace OnlineCoursesPlatForm.Application.Features.Courses.Commands.PublishCourse;
public record PublishCourseCommand(Guid CourseId, string RequestingInstructorId) : IRequest<Result>;
