using OnlineCoursesPlatForm.Core.Identity;

namespace OnlineCoursesPlatForm.Core.Interfaces
{
    public interface IJwtTokenGenerator
    {
        string GenerateToken(ApplicationUser user, IList<string> roles);
    }
}
