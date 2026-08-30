using MediatR;
using OnlineCoursesPlatForm.Application.DTO.Category;
using OnlineCoursesPlatForm.Core.Common;
namespace OnlineCoursesPlatForm.Application.Features.Categories.Queries.GetCategoryById;
public record GetCategoryByIdQuery(Guid Id) : IRequest<Result<CategoryDetailsDto>>;
