using MediatR;
using OnlineCoursesPlatForm.Core.Common;
namespace OnlineCoursesPlatForm.Application.Features.Courses.Commands.DeleteCourse;
public record DeleteCourseCommand(Guid CourseId, string RequestingInstructorId) : IRequest<Result>;
