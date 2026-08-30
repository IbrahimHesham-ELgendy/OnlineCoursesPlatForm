using MediatR;
using OnlineCoursesPlatForm.Application.DTO.Auth;
using OnlineCoursesPlatForm.Core.Common;

namespace OnlineCoursesPlatForm.Application.Features.Auth.Commands.Login;
public record LoginCommand(string Email, string Password) : IRequest<Result<AuthResponseDto>>;
