using MediatR;
using OnlineCoursesPlatForm.Application.DTO.Course;
using OnlineCoursesPlatForm.Core.Common;
namespace OnlineCoursesPlatForm.Application.Features.Courses.Queries.GetCoursesByInstructor;
public record GetCoursesByInstructorQuery(string InstructorId) : IRequest<Result<List<CourseSummaryDto>>>;
