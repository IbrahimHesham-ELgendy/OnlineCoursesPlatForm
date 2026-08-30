using AutoMapper;
using MediatR;
using OnlineCoursesPlatForm.Application.DTO.Category;
using OnlineCoursesPlatForm.Core.Common;
using OnlineCoursesPlatForm.Core.Interfaces;
namespace OnlineCoursesPlatForm.Application.Features.Categories.Queries.GetCategoryById;
public class GetCategoryByIdQueryHandler : IRequestHandler<GetCategoryByIdQuery, Result<CategoryDetailsDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public GetCategoryByIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<CategoryDetailsDto>> Handle(GetCategoryByIdQuery request, CancellationToken cancellationToken)
    {
        var category = await _unitOfWork.Categories.GetByIdAsync(request.Id);
        if (category is null) return Result<CategoryDetailsDto>.Failure("Category not found.");
        return Result<CategoryDetailsDto>.Success(_mapper.Map<CategoryDetailsDto>(category));
    }
}
