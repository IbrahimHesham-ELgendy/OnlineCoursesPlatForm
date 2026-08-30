using MediatR;
using OnlineCoursesPlatForm.Core.Common;
using OnlineCoursesPlatForm.Core.Enums;
namespace OnlineCoursesPlatForm.Application.Features.Quizzes.Commands.CreateQuiz;

public record CreateQuizCommand(
    Guid SectionId,
    string Title,
    int PassingScorePercentage,
    string RequestingInstructorId,
    List<QuizQuestionInput> Questions) : IRequest<Result<Guid>>;

public record QuizQuestionInput(string Text, QuestionType Type, List<QuizOptionInput> Options);
public record QuizOptionInput(string Text, bool IsCorrect);
