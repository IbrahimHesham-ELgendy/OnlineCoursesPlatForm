using MediatR;
using OnlineCoursesPlatForm.Core.Common;
namespace OnlineCoursesPlatForm.Application.Features.Users.Commands.SetUserActiveStatus;
public record SetUserActiveStatusCommand(string UserId, bool IsActive) : IRequest<Result>;
