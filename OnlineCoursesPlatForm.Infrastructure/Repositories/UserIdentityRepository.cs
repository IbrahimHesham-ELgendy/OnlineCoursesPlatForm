using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using OnlineCoursesPlatForm.Core.Common;
using OnlineCoursesPlatForm.Core.Identity;
using OnlineCoursesPlatForm.Core.Interfaces;

namespace OnlineCoursesPlatForm.Infrastructure.Repositories
{
    internal class UserIdentityRepository : IUserIdentityRepository
    {
        private readonly UserManager<ApplicationUser> _userManager;
        public UserIdentityRepository(UserManager<ApplicationUser> userManager) => _userManager = userManager;

        public Task<ApplicationUser?> FindByIdAsync(string userId) =>
            _userManager.Users.FirstOrDefaultAsync(u => u.Id == userId);

        public Task<ApplicationUser?> FindByEmailAsync(string email) =>
            _userManager.FindByEmailAsync(email);

        public async Task<IReadOnlyList<ApplicationUser>> GetAllActiveUsersAsync() =>
            await _userManager.Users.Where(u => !u.IsDeleted).ToListAsync();

        public async Task<IReadOnlyList<ApplicationUser>> GetInstructorsAsync()
        {
            var instructors = await _userManager.GetUsersInRoleAsync("Instructor");
            return instructors.Where(u => !u.IsDeleted).ToList();
        }

        public async Task<Result<string>> CreateUserAsync(ApplicationUser user, string password, string role)
        {
            var existing = await _userManager.FindByEmailAsync(user.Email!);
            if (existing is not null)
                return Result<string>.Failure("A user with this email already exists.");

            var identityResult = await _userManager.CreateAsync(user, password);
            if (!identityResult.Succeeded)
                return Result<string>.Failure(identityResult.Errors.Select(e => e.Description));

            await _userManager.AddToRoleAsync(user, role);
            return Result<string>.Success(user.Id);
        }

        public async Task<Result> SetActiveStatusAsync(string userId, bool isActive)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user is null) return Result.Failure("User not found.");
            user.IsActive = isActive;
            var identityResult = await _userManager.UpdateAsync(user);
            return identityResult.Succeeded ? Result.Success() : Result.Failure(identityResult.Errors.Select(e => e.Description));
        }

        public async Task<ApplicationUser?> ValidateCredentialsAsync(string email, string password)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user is null || user.IsDeleted) return null;
            var isValid = await _userManager.CheckPasswordAsync(user, password);
            return isValid ? user : null;
        }

        public async Task<IList<string>> GetRolesAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            return user is null ? new List<string>() : await _userManager.GetRolesAsync(user);
        }

        public async Task<Result> AssignRoleAsync(string userId, string role)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user is null) return Result.Failure("User not found.");
            var identityResult = await _userManager.AddToRoleAsync(user, role);
            return identityResult.Succeeded ? Result.Success() : Result.Failure(identityResult.Errors.Select(e => e.Description));
        }
    }
}
