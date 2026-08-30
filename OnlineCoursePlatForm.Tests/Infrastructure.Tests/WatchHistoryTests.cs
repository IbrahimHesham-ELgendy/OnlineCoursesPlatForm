using FluentAssertions;
using OnlineCoursesPlatForm.Core.Entities;
using OnlineCoursesPlatForm.Infrastructure.Repositories;

namespace OnlineCoursesPlatForm.Tests.Infrastructure.Tests
{
    public class WatchHistoryTests
    {
        [Fact]
        public async Task IsStudentWatchLessonAsync_ShouldReturnTrue_IfStudentWatchedLesson()
        {
            // Arrange.
            var _Context = TestDbContextFactory.Create();
            var _WatchHistoryRepository = new WatchHistoryRepository(_Context);

            var WatchHistory = new WatchHistory()
            {
                ID = 1,
                WatchedMinutes = 60,
                StudentID = "Student 1",
                LessonID = 1,
            };
            await _Context.WatchHistories.AddAsync(WatchHistory);
            await _Context.SaveChangesAsync();

            // Act.
            var Result = await _WatchHistoryRepository.IsStudentWatchLessonAsync(WatchHistory.StudentID, WatchHistory.LessonID);

            // Assert.
            Result.Should().BeTrue();
        }

        [Fact]
        public async Task IsStudentWatchLessonAsync_ShouldReturnFalse_IfStudentDoesNotWatchLesson()
        {
            // Arrange.
            var _Context = TestDbContextFactory.Create();
            var _WatchHistoryRepository = new WatchHistoryRepository(_Context);

            // Act.
            var Result = await _WatchHistoryRepository.IsStudentWatchLessonAsync("Student 99", 99);

            // Assert.
            Result.Should().BeFalse();
        }
    }
}
