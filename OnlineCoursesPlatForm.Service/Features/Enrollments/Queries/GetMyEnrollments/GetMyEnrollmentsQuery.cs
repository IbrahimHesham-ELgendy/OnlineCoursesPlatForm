using MediatR;
using OnlineCoursesPlatForm.Application.DTO.Enrollment;
using OnlineCoursesPlatForm.Core.Common;
namespace OnlineCoursesPlatForm.Application.Features.Enrollments.Queries.GetMyEnrollments;
public record GetMyEnrollmentsQuery(string StudentId) : IRequest<Result<List<EnrollmentDto>>>;
