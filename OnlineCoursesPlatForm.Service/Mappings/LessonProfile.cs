using AutoMapper;
using OnlineCoursesPlatForm.Application.DTO.Lesson;
using OnlineCoursesPlatForm.Core.Entities;
namespace OnlineCoursesPlatForm.Application.Mappings;
public class LessonProfile : Profile
{
    public LessonProfile()
    {
        CreateMap<Lesson, LessonSummaryDto>();
        CreateMap<Lesson, LessonDetailsDto>();
    }
}
