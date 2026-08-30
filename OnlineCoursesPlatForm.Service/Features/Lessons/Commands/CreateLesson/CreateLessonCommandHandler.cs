using MediatR;
using Microsoft.EntityFrameworkCore;
using OnlineCoursesPlatForm.Core.Common;
using OnlineCoursesPlatForm.Core.Entities;
using OnlineCoursesPlatForm.Core.Interfaces;
namespace OnlineCoursesPlatForm.Application.Features.Lessons.Commands.CreateLesson;
public class CreateLessonCommandHandler : IRequestHandler<CreateLessonCommand, Result<Guid>>
{
    private readonly IUnitOfWork _unitOfWork;
    public CreateLessonCommandHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<Result<Guid>> Handle(CreateLessonCommand request, CancellationToken cancellationToken)
    {
        var section = await _unitOfWork.Sections.Query()
            .Include(s => s.Course)
            .FirstOrDefaultAsync(s => s.Id == request.SectionId, cancellationToken);

        if (section is null) return Result<Guid>.Failure("Section not found.");
        if (section.Course.InstructorId != request.RequestingInstructorId)
            return Result<Guid>.Failure("You are not allowed to modify this course.");

        var order = await _unitOfWork.Lessons.GetNextOrderAsync(request.SectionId);
        var lesson = new Lesson
        {
            SectionId = request.SectionId,
            Title = request.Title.Trim(),
            Content = request.Content,
            VideoUrl = request.VideoUrl,
            DurationMinutes = request.DurationMinutes,
            Order = order
        };

        await _unitOfWork.Lessons.AddAsync(lesson);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result<Guid>.Success(lesson.Id);
    }
}
