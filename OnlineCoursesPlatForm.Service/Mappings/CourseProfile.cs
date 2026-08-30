using AutoMapper;
using OnlineCoursesPlatForm.Application.DTO.Course;
using OnlineCoursesPlatForm.Core.Entities;
namespace OnlineCoursesPlatForm.Application.Mappings;
public class CourseProfile : Profile
{
    public CourseProfile()
    {
        CreateMap<Course, CourseSummaryDto>()
            .ForMember(d => d.CategoryName, o => o.MapFrom(s => s.Category.Name))
            .ForMember(d => d.InstructorName, o => o.MapFrom(s => s.Instructor.FirstName + " " + s.Instructor.LastName))
            .ForMember(d => d.Level, o => o.MapFrom(s => s.Level.ToString()))
            .ForMember(d => d.Status, o => o.MapFrom(s => s.Status.ToString()))
            .ForMember(d => d.SectionsCount, o => o.MapFrom(s => s.Sections.Count));

        CreateMap<Course, CourseDetailsDto>()
            .ForMember(d => d.CategoryName, o => o.MapFrom(s => s.Category.Name))
            .ForMember(d => d.InstructorName, o => o.MapFrom(s => s.Instructor.FirstName + " " + s.Instructor.LastName))
            .ForMember(d => d.Level, o => o.MapFrom(s => s.Level.ToString()))
            .ForMember(d => d.Status, o => o.MapFrom(s => s.Status.ToString()))
            .ForMember(d => d.Sections, o => o.MapFrom(s => s.Sections.OrderBy(sec => sec.Order)));
    }
}
