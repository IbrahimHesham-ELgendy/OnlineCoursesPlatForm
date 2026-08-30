using MediatR;
using Microsoft.Extensions.Options;
using OnlineCoursesPlatForm.Application.DTO.Auth;
using OnlineCoursesPlatForm.Application.Features.Auth.Commands.Register;
using OnlineCoursesPlatForm.Core.Common;
using OnlineCoursesPlatForm.Core.Identity;
using OnlineCoursesPlatForm.Core.Interfaces;

namespace OCP.Application.Features.Auth.Commands.Register;
public class RegisterCommandHandler : IRequestHandler<RegisterCommand, Result<AuthResponseDto>>
{
    private readonly IUserIdentityRepository _userIdentityRepository;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;
    private readonly JwtSettings _jwtSettings;

    public RegisterCommandHandler(IUserIdentityRepository userIdentityRepository, IJwtTokenGenerator jwtTokenGenerator, IOptions<JwtSettings> jwtSettings)
    {
        _userIdentityRepository = userIdentityRepository;
        _jwtTokenGenerator = jwtTokenGenerator;
        _jwtSettings = jwtSettings.Value;
    }

    public async Task<Result<AuthResponseDto>> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        var user = new ApplicationUser
        {
            UserName = request.Email,
            Email = request.Email,
            FirstName = request.FirstName.Trim(),
            LastName = request.LastName.Trim(),
            IsActive = true
        };

        var createResult = await _userIdentityRepository.CreateUserAsync(user, request.Password, request.Role);
        if (!createResult.Succeeded)
            return Result<AuthResponseDto>.Failure(createResult.Errors);

        var roles = await _userIdentityRepository.GetRolesAsync(user.Id);
        var token = _jwtTokenGenerator.GenerateToken(user, roles);

        return Result<AuthResponseDto>.Success(new AuthResponseDto
        {
            Token = token,
            ExpiresAtUtc = DateTime.UtcNow.AddDays(_jwtSettings.DurationInDays),
            UserId = user.Id,
            Email = user.Email!,
            FullName = user.FullName,
            Roles = roles.ToList()
        });
    }
}
