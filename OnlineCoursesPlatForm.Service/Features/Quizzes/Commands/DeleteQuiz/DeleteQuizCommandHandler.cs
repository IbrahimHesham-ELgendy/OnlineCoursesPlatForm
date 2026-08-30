using MediatR;
using Microsoft.EntityFrameworkCore;
using OnlineCoursesPlatForm.Core.Common;
using OnlineCoursesPlatForm.Core.Interfaces;
namespace OnlineCoursesPlatForm.Application.Features.Quizzes.Commands.DeleteQuiz;
public class DeleteQuizCommandHandler : IRequestHandler<DeleteQuizCommand, Result>
{
    private readonly IUnitOfWork _unitOfWork;
    public DeleteQuizCommandHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<Result> Handle(DeleteQuizCommand request, CancellationToken cancellationToken)
    {
        var quiz = await _unitOfWork.Quizzes.Query()
            .Include(q => q.Section).ThenInclude(s => s.Course)
            .FirstOrDefaultAsync(q => q.Id == request.QuizId, cancellationToken);

        if (quiz is null) return Result.Failure("Quiz not found.");
        if (quiz.Section.Course.InstructorId != request.RequestingInstructorId)
            return Result.Failure("You are not allowed to modify this course.");

        _unitOfWork.Quizzes.Remove(quiz);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
