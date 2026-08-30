using AutoMapper;
using OnlineCoursesPlatForm.Application.DTO.Quiz;
using OnlineCoursesPlatForm.Core.Entities.OnlineCoursesPlatForm.Core.Entities;
namespace OnlineCoursesPlatForm.Application.Mappings;
public class QuizProfile : Profile
{
    public QuizProfile()
    {
        CreateMap<Quiz, QuizSummaryDto>()
            .ForMember(d => d.QuestionsCount, o => o.MapFrom(s => s.Questions.Count));
    }
}

