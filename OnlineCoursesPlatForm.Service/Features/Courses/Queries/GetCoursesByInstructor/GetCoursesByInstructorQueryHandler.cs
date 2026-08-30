using AutoMapper;
using MediatR;
using OnlineCoursesPlatForm.Application.DTO.Course;
using OnlineCoursesPlatForm.Core.Common;
using OnlineCoursesPlatForm.Core.Interfaces;
namespace OnlineCoursesPlatForm.Application.Features.Courses.Queries.GetCoursesByInstructor;
public class GetCoursesByInstructorQueryHandler : IRequestHandler<GetCoursesByInstructorQuery, Result<List<CourseSummaryDto>>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public GetCoursesByInstructorQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<List<CourseSummaryDto>>> Handle(GetCoursesByInstructorQuery request, CancellationToken cancellationToken)
    {
        var courses = await _unitOfWork.Courses.GetByInstructorAsync(request.InstructorId);
        return Result<List<CourseSummaryDto>>.Success(_mapper.Map<List<CourseSummaryDto>>(courses));
    }
}
