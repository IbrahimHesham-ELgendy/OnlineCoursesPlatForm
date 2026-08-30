using AutoMapper;
using MediatR;
using OnlineCoursesPlatForm.Application.DTO.Enrollment;
using OnlineCoursesPlatForm.Core.Common;
using OnlineCoursesPlatForm.Core.Interfaces;
namespace OnlineCoursesPlatForm.Application.Features.Enrollments.Queries.GetMyEnrollments;
public class GetMyEnrollmentsQueryHandler : IRequestHandler<GetMyEnrollmentsQuery, Result<List<EnrollmentDto>>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public GetMyEnrollmentsQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<List<EnrollmentDto>>> Handle(GetMyEnrollmentsQuery request, CancellationToken cancellationToken)
    {
        var enrollments = await _unitOfWork.Enrollments.GetByStudentAsync(request.StudentId);
        return Result<List<EnrollmentDto>>.Success(_mapper.Map<List<EnrollmentDto>>(enrollments));
    }
}
