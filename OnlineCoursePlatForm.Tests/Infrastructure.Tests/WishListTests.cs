using FluentAssertions;
using OnlineCoursesPlatForm.Core.Entities;
using OnlineCoursesPlatForm.Infrastructure.Repositories;

namespace OnlineCoursesPlatForm.Tests.Infrastructure.Tests
{
    public class WishListTests
    {
        [Fact]
        public async Task DoesStudentAddedCourseToWishListAsync_ShouldReturnTrue_IfStudentAddedCourseToWishList()
        {
            // Arrange.
            var _Context = TestDbContextFactory.Create();
            var _WishListRepository = new WishListRepository(_Context);

            var WishList = new WishList()
            {
                ID = 1,
                CourseID = 1,
                StudentID = "Student 1",
            };
            await _WishListRepository.AddAsync(WishList);
            await _Context.SaveChangesAsync();

            // Act.
            var Result = await _WishListRepository.DoesStudentAddedCourseToWishListAsync(WishList.StudentID, WishList.CourseID);

            // Assert.
            Result.Should().BeTrue();
        }

        [Fact]
        public async Task DoesStudentAddedCourseToWishListAsync_ShouldReturnFalse_IfStudentDoesNotAddCourseToWishList()
        {
            // Arrange.
            var _Context = TestDbContextFactory.Create();
            var _WishListRepository = new WishListRepository(_Context);

            // Act.
            var Result = await _WishListRepository.DoesStudentAddedCourseToWishListAsync("Student 99", 99);

            // Assert.
            Result.Should().BeFalse();
        }

        [Fact]
        public async Task GetByIDsAsync_ShouldReturnWishList_IfStudentExists_AndCourseExists()
        {
            // Arrange.
            var _Context = TestDbContextFactory.Create();
            var _WishListRepository = new WishListRepository(_Context);

            var WishList = new WishList()
            {
                ID = 1,
                CourseID = 1,
                StudentID = "Student 1",
            };
            await _WishListRepository.AddAsync(WishList);
            await _Context.SaveChangesAsync();

            // Act.
            var Result = await _WishListRepository.GetByIDsAsync(WishList.StudentID, WishList.CourseID);

            // Assert.
            Result.Should().NotBeNull();
            Result.StudentID.Should().Be(WishList.StudentID);
            Result.CourseID.Should().Be(WishList.CourseID);
        }

        [Fact]
        public async Task GetByIDsAsync_ShouldReturnNull_IfStudentExists_AndCourseNotFound()
        {
            // Arrange.
            var _Context = TestDbContextFactory.Create();
            var _WishListRepository = new WishListRepository(_Context);

            var WishList = new WishList()
            {
                ID = 1,
                CourseID = 1,
                StudentID = "Student 1",
            };
            await _WishListRepository.AddAsync(WishList);
            await _Context.SaveChangesAsync();

            // Act.
            var Result = await _WishListRepository.GetByIDsAsync(WishList.StudentID, 99);

            // Assert.
            Result.Should().BeNull();
        }

        [Fact]
        public async Task GetAllWithAllDetailsAsync_ShouldReturnAllWishListsForStudent()
        {
            // Arrange.
            var _Context = TestDbContextFactory.Create();
            var _WishListRepository = new WishListRepository(_Context);

            var Instructor = new ApplicationUser()
            {
                Id = "Instructor 1",
                FullName = "Ahmed Ashraf",
            };
            await _Context.Instractors.AddAsync(Instructor);

            var Course1 = new Course()
            {
                ID = 1,
                Title = "Course 1",
                Description = "Description 1",
                InstructorID = "Instructor 1"
            };
            var Course2 = new Course()
            {
                ID = 2,
                Title = "Course 2",
                Description = "Description 2",
                InstructorID = "Instructor 1"
            };
            await _Context.Courses.AddRangeAsync(Course1, Course2);

            var WishList1 = new WishList()
            {
                ID = 1,
                CourseID = 1,
                StudentID = "Student 1",
            };
            var WishList2 = new WishList()
            {
                ID = 2,
                CourseID = 2,
                StudentID = "Student 1",
            };
            await _Context.WishLists.AddRangeAsync(WishList1, WishList2);
            await _Context.SaveChangesAsync();

            // Act.
            var Result = await _WishListRepository.GetAllWithAllDetailsAsync("Student 1");

            // Assert.
            Result.Should().HaveCount(2);
        }
    }
}
