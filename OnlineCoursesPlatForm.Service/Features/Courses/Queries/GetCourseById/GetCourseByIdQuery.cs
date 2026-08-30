using MediatR;
using OnlineCoursesPlatForm.Application.DTO.Course;
using OnlineCoursesPlatForm.Core.Common;
namespace OnlineCoursesPlatForm.Application.Features.Courses.Queries.GetCourseById;
public record GetCourseByIdQuery(Guid Id) : IRequest<Result<CourseDetailsDto>>;
