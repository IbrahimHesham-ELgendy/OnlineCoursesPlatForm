using AutoMapper;
using MediatR;
using OnlineCoursesPlatForm.Application.DTO.Assignment;
using OnlineCoursesPlatForm.Core.Common;
using OnlineCoursesPlatForm.Core.Interfaces;
namespace OnlineCoursesPlatForm.Application.Features.Assignments.Queries.GetAssignmentSubmissions;
public class GetAssignmentSubmissionsQueryHandler : IRequestHandler<GetAssignmentSubmissionsQuery, Result<List<AssignmentSubmissionDto>>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public GetAssignmentSubmissionsQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<List<AssignmentSubmissionDto>>> Handle(GetAssignmentSubmissionsQuery request, CancellationToken cancellationToken)
    {
        var submissions = await _unitOfWork.AssignmentSubmissions.GetByAssignmentAsync(request.AssignmentId);
        return Result<List<AssignmentSubmissionDto>>.Success(_mapper.Map<List<AssignmentSubmissionDto>>(submissions));
    }
}
