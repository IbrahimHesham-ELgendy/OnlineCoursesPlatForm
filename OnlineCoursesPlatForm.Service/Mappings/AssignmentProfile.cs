using AutoMapper;
using OnlineCoursesPlatForm.Application.DTO.Assignment;
using OnlineCoursesPlatForm.Core.Entities;
namespace OnlineCoursesPlatForm.Application.Mappings;
public class AssignmentProfile : Profile
{
    public AssignmentProfile()
    {
        CreateMap<Assignment, AssignmentSummaryDto>();
        CreateMap<AssignmentSubmission, AssignmentSubmissionDto>()
            .ForMember(d => d.StudentName, o => o.MapFrom(s => s.Student.FirstName + " " + s.Student.LastName))
            .ForMember(d => d.Status, o => o.MapFrom(s => s.Status.ToString()));
    }
}
