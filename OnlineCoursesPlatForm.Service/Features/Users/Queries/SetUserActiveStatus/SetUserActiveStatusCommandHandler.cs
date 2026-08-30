using MediatR;
using OnlineCoursesPlatForm.Application.Features.Users.Commands.SetUserActiveStatus;
using OnlineCoursesPlatForm.Core.Common;
using OnlineCoursesPlatForm.Core.Interfaces;
namespace OCP.Application.Features.Users.Commands.SetUserActiveStatus;
public class SetUserActiveStatusCommandHandler : IRequestHandler<SetUserActiveStatusCommand, Result>
{
    private readonly IUserIdentityRepository _userIdentityRepository;
    public SetUserActiveStatusCommandHandler(IUserIdentityRepository userIdentityRepository) => _userIdentityRepository = userIdentityRepository;

    public Task<Result> Handle(SetUserActiveStatusCommand request, CancellationToken cancellationToken) =>
        _userIdentityRepository.SetActiveStatusAsync(request.UserId, request.IsActive);
}
