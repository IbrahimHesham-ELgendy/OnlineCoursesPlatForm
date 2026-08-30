using AutoMapper;
using OnlineCoursesPlatForm.Application.DTO.Section;
using OnlineCoursesPlatForm.Core.Entities;
namespace OnlineCoursesPlatForm.Application.Mappings;
public class SectionProfile : Profile
{
    public SectionProfile()
    {
        CreateMap<Section, SectionDto>()
            .ForMember(d => d.Lessons, o => o.MapFrom(s => s.Lessons.OrderBy(l => l.Order)))
            .ForMember(d => d.Quizzes, o => o.MapFrom(s => s.Quizzes))
            .ForMember(d => d.Assignments, o => o.MapFrom(s => s.Assignments));
    }
}
