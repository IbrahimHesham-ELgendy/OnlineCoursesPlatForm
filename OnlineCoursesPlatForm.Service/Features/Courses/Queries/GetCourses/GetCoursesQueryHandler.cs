using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using OnlineCoursesPlatForm.Application.DTO.Course;
using OnlineCoursesPlatForm.Core.Common;
using OnlineCoursesPlatForm.Core.Enums;
using OnlineCoursesPlatForm.Core.Interfaces;
namespace OnlineCoursesPlatForm.Application.Features.Courses.Queries.GetCourses;
public class GetCoursesQueryHandler : IRequestHandler<GetCoursesQuery, Result<List<CourseSummaryDto>>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public GetCoursesQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<List<CourseSummaryDto>>> Handle(GetCoursesQuery request, CancellationToken cancellationToken)
    {
        // Public catalog only shows Published courses.
        var query = _unitOfWork.Courses.Query().Where(c => c.Status == CourseStatus.Published);

        if (request.CategoryId.HasValue)
            query = query.Where(c => c.CategoryId == request.CategoryId.Value);
        if (request.Level.HasValue)
            query = query.Where(c => c.Level == request.Level.Value);
        if (!string.IsNullOrWhiteSpace(request.Search))
            query = query.Where(c => c.Title.Contains(request.Search));

        var courses = await query
            .ProjectTo<CourseSummaryDto>(_mapper.ConfigurationProvider)
            .ToListAsync(cancellationToken);

        return Result<List<CourseSummaryDto>>.Success(courses);
    }
}
