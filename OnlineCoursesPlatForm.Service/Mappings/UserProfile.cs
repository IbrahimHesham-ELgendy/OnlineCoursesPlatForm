using AutoMapper;
using OnlineCoursesPlatForm.Application.DTO.User;
using OnlineCoursesPlatForm.Core.Identity;
namespace OnlineCoursesPlatForm.Application.Mappings;
public class UserProfile : Profile
{
    public UserProfile()
    {
        CreateMap<ApplicationUser, UserSummaryDto>()
            .ForMember(d => d.FullName, o => o.MapFrom(s => s.FirstName + " " + s.LastName));
        CreateMap<ApplicationUser, UserDetailsDto>()
            .ForMember(d => d.FullName, o => o.MapFrom(s => s.FirstName + " " + s.LastName));
    }
}
