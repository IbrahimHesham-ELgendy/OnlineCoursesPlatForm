using AutoMapper;
using MediatR;
using OnlineCoursesPlatForm.Application.DTO.User;
using OnlineCoursesPlatForm.Core.Common;
using OnlineCoursesPlatForm.Core.Interfaces;
namespace OnlineCoursesPlatForm.Application.Features.Users.Queries.GetUsers;
public class GetUsersQueryHandler : IRequestHandler<GetUsersQuery, Result<List<UserSummaryDto>>>
{
    private readonly IUserIdentityRepository _userIdentityRepository;
    private readonly IMapper _mapper;
    public GetUsersQueryHandler(IUserIdentityRepository userIdentityRepository, IMapper mapper)
    {
        _userIdentityRepository = userIdentityRepository;
        _mapper = mapper;
    }

    public async Task<Result<List<UserSummaryDto>>> Handle(GetUsersQuery request, CancellationToken cancellationToken)
    {
        var users = await _userIdentityRepository.GetAllActiveUsersAsync();
        return Result<List<UserSummaryDto>>.Success(_mapper.Map<List<UserSummaryDto>>(users));
    }
}
