using MediatR;
using OnlineCoursesPlatForm.Core.Common;
namespace OnlineCoursesPlatForm.Application.Features.Lessons.Commands.DeleteLesson;
public record DeleteLessonCommand(Guid LessonId, string RequestingInstructorId) : IRequest<Result>;
