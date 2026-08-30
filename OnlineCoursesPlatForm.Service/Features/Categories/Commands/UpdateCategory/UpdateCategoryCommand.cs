using MediatR;
using OnlineCoursesPlatForm.Core.Common;
namespace OnlineCoursesPlatForm.Application.Features.Categories.Commands.UpdateCategory;
public record UpdateCategoryCommand(Guid Id, string Name, string? Description) : IRequest<Result>;
