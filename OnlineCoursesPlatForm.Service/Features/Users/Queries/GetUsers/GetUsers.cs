using MediatR;
using OnlineCoursesPlatForm.Application.DTO.User;
using OnlineCoursesPlatForm.Core.Common;
namespace OnlineCoursesPlatForm.Application.Features.Users.Queries.GetUsers;
public record GetUsersQuery : IRequest<Result<List<UserSummaryDto>>>;
