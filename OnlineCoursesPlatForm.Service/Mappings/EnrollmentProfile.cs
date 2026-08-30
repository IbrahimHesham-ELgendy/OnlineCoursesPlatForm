using AutoMapper;
using OnlineCoursesPlatForm.Application.DTO.Enrollment;
using OnlineCoursesPlatForm.Core.Entities;
namespace OnlineCoursesPlatForm.Application.Mappings;
public class EnrollmentProfile : Profile
{
    public EnrollmentProfile()
    {
        CreateMap<Enrollment, EnrollmentDto>()
            .ForMember(d => d.CourseTitle, o => o.MapFrom(s => s.Course.Title));
    }
}
