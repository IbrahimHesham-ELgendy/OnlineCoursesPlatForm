using MediatR;
using OnlineCoursesPlatForm.Application.DTO.User;
using OnlineCoursesPlatForm.Core.Common;
namespace OnlineCoursesPlatForm.Application.Features.Users.Queries.GetInstructors;
public record GetInstructorsQuery : IRequest<Result<List<InstructorSummaryDto>>>;
