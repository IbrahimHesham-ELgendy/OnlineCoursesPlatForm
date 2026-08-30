using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using OnlineCoursesPlatForm.Core.Entities;
using OnlineCoursesPlatForm.Core.Enums;
using OnlineCoursesPlatForm.Core.Identity;

namespace OnlineCoursesPlatForm.Infrastructure.Data.Seed
{
    public static class DataSeeder
    {
        private static readonly string[] Roles = { "Admin", "Instructor", "Student" };

        public static async Task SeedAsync(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<OcpDbContext>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("DataSeeder");

            await context.Database.MigrateAsync();

            await SeedRolesAsync(roleManager, logger);
            var admin = await SeedAdminAsync(userManager, logger);
            var instructor = await SeedInstructorAsync(userManager, logger);
            await SeedCatalogAsync(context, instructor, logger);
        }

        private static async Task SeedRolesAsync(RoleManager<IdentityRole> roleManager, ILogger logger)
        {
            foreach (var role in Roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                    logger.LogInformation("Seeded role: {Role}", role);
                }
            }
        }

        private static async Task<ApplicationUser> SeedAdminAsync(UserManager<ApplicationUser> userManager, ILogger logger)
        {
            const string email = "admin@ocp.local";
            var existing = await userManager.FindByEmailAsync(email);
            if (existing is not null) return existing;

            var admin = new ApplicationUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true,
                FirstName = "System",
                LastName = "Admin",
                IsActive = true
            };
            var result = await userManager.CreateAsync(admin, "Admin@12345");
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(admin, "Admin");
                logger.LogInformation("Seeded admin user: {Email}", email);
            }
            return admin;
        }

        private static async Task<ApplicationUser> SeedInstructorAsync(UserManager<ApplicationUser> userManager, ILogger logger)
        {
            const string email = "instructor@ocp.local";
            var existing = await userManager.FindByEmailAsync(email);
            if (existing is not null) return existing;

            var instructor = new ApplicationUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true,
                FirstName = "Default",
                LastName = "Instructor",
                Bio = "Seed instructor account for initial content.",
                IsActive = true
            };
            var result = await userManager.CreateAsync(instructor, "Instructor@12345");
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(instructor, "Instructor");
                logger.LogInformation("Seeded instructor user: {Email}", email);
            }
            return instructor;
        }

        private static async Task SeedCatalogAsync(OcpDbContext context, ApplicationUser instructor, ILogger logger)
        {
            if (context.Categories.Any()) return;

            var programming = new Category { Name = "Programming", Description = "Software development courses" };
            var design = new Category { Name = "Design", Description = "UI/UX and graphic design courses" };
            context.Categories.AddRange(programming, design);
            await context.SaveChangesAsync();

            var course = new Course
            {
                Title = "Introduction to C# and .NET",
                Description = "A beginner-friendly course covering C# fundamentals and .NET basics.",
                Level = CourseLevel.Beginner,
                Status = CourseStatus.Published,
                Language = "English",
                InstructorId = instructor.Id,
                CategoryId = programming.Id
            };
            context.Courses.Add(course);
            await context.SaveChangesAsync();

            var section = new Section { Title = "Getting Started", Order = 1, CourseId = course.Id };
            context.Sections.Add(section);
            await context.SaveChangesAsync();

            context.Lessons.AddRange(
                new Lesson { Title = "Setting up your environment", Content = "Install the .NET SDK and an IDE.", DurationMinutes = 10, Order = 1, SectionId = section.Id },
                new Lesson { Title = "Your first C# program", Content = "Write and run a Hello World app.", DurationMinutes = 15, Order = 2, SectionId = section.Id }
            );
            await context.SaveChangesAsync();

            logger.LogInformation("Seeded catalog: categories, course, section, lessons.");
        }
    }
}
