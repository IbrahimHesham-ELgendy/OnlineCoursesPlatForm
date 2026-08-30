using OnlineCoursesPlatForm.Core.Common;
using OnlineCoursesPlatForm.Core.Identity;

namespace OnlineCoursesPlatForm.Core.Interfaces
{
    public interface IUserIdentityRepository
    {
        Task<ApplicationUser?> FindByIdAsync(string userId);
        Task<ApplicationUser?> FindByEmailAsync(string email);
        Task<IReadOnlyList<ApplicationUser>> GetAllActiveUsersAsync();
        Task<IReadOnlyList<ApplicationUser>> GetInstructorsAsync();
        Task<Result<string>> CreateUserAsync(ApplicationUser user, string password, string role);
        Task<Result> SetActiveStatusAsync(string userId, bool isActive);
        Task<ApplicationUser?> ValidateCredentialsAsync(string email, string password);
        Task<IList<string>> GetRolesAsync(string userId);
        Task<Result> AssignRoleAsync(string userId, string role);
    }
}
