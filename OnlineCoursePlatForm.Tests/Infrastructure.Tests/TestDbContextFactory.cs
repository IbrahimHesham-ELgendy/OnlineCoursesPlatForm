using Microsoft.EntityFrameworkCore;
using OnlineCoursesPlatForm.Infrastructure.Data;

namespace OnlineCoursesPlatForm.Tests.Infrastructure.Tests
{
    public static class TestDbContextFactory
    {
        public static AppDbContext Create()
        {
            var Options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            return new AppDbContext(Options);
        }
    }
}
