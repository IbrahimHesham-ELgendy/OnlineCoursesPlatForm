using MediatR;
using OnlineCoursesPlatForm.Core.Common;
namespace OnlineCoursesPlatForm.Application.Features.Categories.Commands.DeleteCategory;
public record DeleteCategoryCommand(Guid Id) : IRequest<Result>;
