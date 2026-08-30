using MediatR;
using OnlineCoursesPlatForm.Application.DTO.Category;
using OnlineCoursesPlatForm.Core.Common;
namespace OnlineCoursesPlatForm.Application.Features.Categories.Queries.GetCategories;
public record GetCategoriesQuery : IRequest<Result<List<CategorySummaryDto>>>;
