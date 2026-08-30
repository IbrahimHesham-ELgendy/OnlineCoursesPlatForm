using MediatR;
using OnlineCoursesPlatForm.Application.DTO.Auth;
using OnlineCoursesPlatForm.Core.Common;

namespace OnlineCoursesPlatForm.Application.Features.Auth.Commands.Register;
public record RegisterCommand(
    string FirstName,
    string LastName,
    string Email,
    string Password,
    string Role) : IRequest<Result<AuthResponseDto>>;
