using MediatR;
using OnlineCoursesPlatForm.Application.DTO.User;
using OnlineCoursesPlatForm.Core.Common;
using OnlineCoursesPlatForm.Core.Interfaces;
namespace OnlineCoursesPlatForm.Application.Features.Users.Queries.GetInstructors;
public class GetInstructorsQueryHandler : IRequestHandler<GetInstructorsQuery, Result<List<InstructorSummaryDto>>>
{
    private readonly IUserIdentityRepository _userIdentityRepository;
    private readonly IUnitOfWork _unitOfWork;
    public GetInstructorsQueryHandler(IUserIdentityRepository userIdentityRepository, IUnitOfWork unitOfWork)
    {
        _userIdentityRepository = userIdentityRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<List<InstructorSummaryDto>>> Handle(GetInstructorsQuery request, CancellationToken cancellationToken)
    {
        var instructors = await _userIdentityRepository.GetInstructorsAsync();
        var result = new List<InstructorSummaryDto>();
        foreach (var i in instructors)
        {
            var courses = await _unitOfWork.Courses.GetByInstructorAsync(i.Id);
            result.Add(new InstructorSummaryDto { Id = i.Id, FullName = i.FullName, Bio = i.Bio, CoursesCount = courses.Count });
        }
        return Result<List<InstructorSummaryDto>>.Success(result);
    }
}
