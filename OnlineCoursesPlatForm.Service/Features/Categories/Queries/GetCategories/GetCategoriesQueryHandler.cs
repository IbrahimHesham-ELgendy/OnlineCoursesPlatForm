using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using OnlineCoursesPlatForm.Application.DTO.Category;
using OnlineCoursesPlatForm.Core.Common;
using OnlineCoursesPlatForm.Core.Interfaces;
namespace OnlineCoursesPlatForm.Application.Features.Categories.Queries.GetCategories;
public class GetCategoriesQueryHandler : IRequestHandler<GetCategoriesQuery, Result<List<CategorySummaryDto>>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public GetCategoriesQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<List<CategorySummaryDto>>> Handle(GetCategoriesQuery request, CancellationToken cancellationToken)
    {
        var categories = await _unitOfWork.Categories.Query()
            .ProjectTo<CategorySummaryDto>(_mapper.ConfigurationProvider)
            .ToListAsync(cancellationToken);
        return Result<List<CategorySummaryDto>>.Success(categories);
    }
}
