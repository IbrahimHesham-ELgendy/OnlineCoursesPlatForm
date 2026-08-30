using AutoMapper;
using OnlineCoursesPlatForm.Application.DTO.Category;
using OnlineCoursesPlatForm.Core.Entities;
namespace OnlineCoursesPlatForm.Application.Mappings;
public class CategoryProfile : Profile
{
    public CategoryProfile()
    {
        CreateMap<Category, CategorySummaryDto>()
            .ForMember(d => d.CoursesCount, o => o.MapFrom(s => s.Courses.Count(c => !c.IsDeleted)));
        CreateMap<Category, CategoryDetailsDto>();
    }
}
