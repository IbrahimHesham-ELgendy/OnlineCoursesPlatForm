using MediatR;
using OnlineCoursesPlatForm.Core.Common;
namespace OnlineCoursesPlatForm.Application.Features.Enrollments.Commands.EnrollInCourse;
public record EnrollInCourseCommand(string StudentId, Guid CourseId) : IRequest<Result<Guid>>;
