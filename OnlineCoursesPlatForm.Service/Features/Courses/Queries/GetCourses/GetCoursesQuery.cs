using MediatR;
using OnlineCoursesPlatForm.Application.DTO.Course;
using OnlineCoursesPlatForm.Core.Common;
using OnlineCoursesPlatForm.Core.Enums;
namespace OnlineCoursesPlatForm.Application.Features.Courses.Queries.GetCourses;
public record GetCoursesQuery(Guid? CategoryId = null, CourseLevel? Level = null, string? Search = null)
    : IRequest<Result<List<CourseSummaryDto>>>;
