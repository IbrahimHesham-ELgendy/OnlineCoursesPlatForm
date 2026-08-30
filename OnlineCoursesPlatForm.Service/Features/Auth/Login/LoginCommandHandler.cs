using MediatR;
using Microsoft.Extensions.Options;
using OnlineCoursesPlatForm.Application.DTO.Auth;
using OnlineCoursesPlatForm.Core.Common;
using OnlineCoursesPlatForm.Core.Interfaces;

namespace OnlineCoursesPlatForm.Application.Features.Auth.Commands.Login;
public class LoginCommandHandler : IRequestHandler<LoginCommand, Result<AuthResponseDto>>
{
    private readonly IUserIdentityRepository _userIdentityRepository;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;
    private readonly JwtSettings _jwtSettings;

    public LoginCommandHandler(IUserIdentityRepository userIdentityRepository, IJwtTokenGenerator jwtTokenGenerator, IOptions<JwtSettings> jwtSettings)
    {
        _userIdentityRepository = userIdentityRepository;
        _jwtTokenGenerator = jwtTokenGenerator;
        _jwtSettings = jwtSettings.Value;
    }

    public async Task<Result<AuthResponseDto>> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var user = await _userIdentityRepository.ValidateCredentialsAsync(request.Email, request.Password);
        if (user is null) return Result<AuthResponseDto>.Failure("Invalid email or password.");
        if (!user.IsActive) return Result<AuthResponseDto>.Failure("This account has been deactivated.");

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
