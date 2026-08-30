using MediatR;
using OnlineCoursesPlatForm.Core.Common;
namespace OnlineCoursesPlatForm.Application.Features.Categories.Commands.CreateCategory;
public record CreateCategoryCommand(string Name, string? Description) : IRequest<Result<Guid>>;
