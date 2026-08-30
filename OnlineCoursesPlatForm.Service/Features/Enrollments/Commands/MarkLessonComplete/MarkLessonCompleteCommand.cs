using MediatR;
using OnlineCoursesPlatForm.Core.Common;
namespace OnlineCoursesPlatForm.Application.Features.Enrollments.Commands.MarkLessonComplete;
public record MarkLessonCompleteCommand(string StudentId, Guid LessonId) : IRequest<Result>;
