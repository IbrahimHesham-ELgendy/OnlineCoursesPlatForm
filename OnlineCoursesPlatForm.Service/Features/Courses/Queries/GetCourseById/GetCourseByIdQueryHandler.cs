using AutoMapper;
using MediatR;
using OnlineCoursesPlatForm.Application.DTO.Course;
using OnlineCoursesPlatForm.Core.Common;
using OnlineCoursesPlatForm.Core.Interfaces;
namespace OnlineCoursesPlatForm.Application.Features.Courses.Queries.GetCourseById;
public class GetCourseByIdQueryHandler : IRequestHandler<GetCourseByIdQuery, Result<CourseDetailsDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public GetCourseByIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<CourseDetailsDto>> Handle(GetCourseByIdQuery request, CancellationToken cancellationToken)
    {
        var course = await _unitOfWork.Courses.GetWithFullDetailsAsync(request.Id);
        if (course is null) return Result<CourseDetailsDto>.Failure("Course not found.");
        return Result<CourseDetailsDto>.Success(_mapper.Map<CourseDetailsDto>(course));
    }
}
