using MediatR;
using Microsoft.EntityFrameworkCore;
using OnlineCoursesPlatForm.Core.Common;
using OnlineCoursesPlatForm.Core.Entities;
using OnlineCoursesPlatForm.Core.Entities.OnlineCoursesPlatForm.Core.Entities;
using OnlineCoursesPlatForm.Core.Interfaces;
namespace OnlineCoursesPlatForm.Application.Features.Quizzes.Commands.CreateQuiz;
public class CreateQuizCommandHandler : IRequestHandler<CreateQuizCommand, Result<Guid>>
{
    private readonly IUnitOfWork _unitOfWork;
    public CreateQuizCommandHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<Result<Guid>> Handle(CreateQuizCommand request, CancellationToken cancellationToken)
    {
        var section = await _unitOfWork.Sections.Query()
            .Include(s => s.Course)
            .FirstOrDefaultAsync(s => s.Id == request.SectionId, cancellationToken);

        if (section is null) return Result<Guid>.Failure("Section not found.");
        if (section.Course.InstructorId != request.RequestingInstructorId)
            return Result<Guid>.Failure("You are not allowed to modify this course.");

        var quiz = new Quiz
        {
            SectionId = request.SectionId,
            Title = request.Title.Trim(),
            PassingScorePercentage = request.PassingScorePercentage,
            Order = 1
        };

        var questionOrder = 1;
        foreach (var q in request.Questions)
        {
            var question = new QuizQuestion { Text = q.Text.Trim(), Type = q.Type, Order = questionOrder++ };
            foreach (var o in q.Options)
                question.Options.Add(new QuizOption { Text = o.Text.Trim(), IsCorrect = o.IsCorrect });
            quiz.Questions.Add(question);
        }

        await _unitOfWork.Quizzes.AddAsync(quiz);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result<Guid>.Success(quiz.Id);
    }
}
