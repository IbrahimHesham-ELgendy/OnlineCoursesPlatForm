using FluentAssertions;
using OnlineCoursesPlatForm.Core.Entities;
using OnlineCoursesPlatForm.Infrastructure.Repositories;

namespace OnlineCoursesPlatForm.Tests.Infrastructure.Tests
{
    public class RatingTests
    {
        [Fact]
        public async Task IsStudentRateCourseAsync_ShouldReturnTrue_IfStudentRateCourse()
        {
            // Arrange.
            var _Context = TestDbContextFactory.Create();
            var _RatingRepository = new RatingRepository(_Context);

            var Rating = new Rating()
            {
                ID = 1,
                Stars = 5,
                Review = "Review 1",
                StudentID = "Student 1",
                CourseID = 1,
            };
            await _Context.AddAsync(Rating);
            await _Context.SaveChangesAsync();

            // Act.
            var Result = await _RatingRepository.IsStudentRateCourseAsync(Rating.StudentID, Rating.CourseID);

            // Assert.
            Result.Should().BeTrue();
        }

        [Fact]
        public async Task IsStudentRateCourseAsync_ShouldReturnFalse_IfStudentDoesNotRateCourse()
        {
            // Arrange.
            var _Context = TestDbContextFactory.Create();
            var _RatingRepository = new RatingRepository(_Context);

            // Act.
            var Result = await _RatingRepository.IsStudentRateCourseAsync("Student 99", 99);

            // Assert.
            Result.Should().BeFalse();
        }
    }
}
