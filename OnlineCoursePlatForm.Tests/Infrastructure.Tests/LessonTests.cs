using FluentAssertions;
using OnlineCoursesPlatForm.Core.Entities;
using OnlineCoursesPlatForm.Infrastructure.Repositories;

namespace OnlineCoursesPlatForm.Tests.Infrastructure.Tests
{
    public class LessonTests
    {
        [Fact]
        public async Task GetByIDAsync_ShouldReturnLesson_WhenLessonExists()
        {
            // Arrange
            var _Context = TestDbContextFactory.Create();
            var _LessonRepository = new LessonRepository(_Context);

            var Course = new Course
            {
                ID = 1,
                Title = "Title 1",
                Description = "Description 1",
                Price = 450,
                InstructorID = "Instructor 1"
            };
            await _Context.Courses.AddAsync(Course);

            var Lesson = new Lesson
            {
                ID = 1,
                VideoURL = "https://www.youtube.com/watch?v=qKwscM4PNes",
                DurationInMinutes = 60,
                CourseID = 1
            };
            await _Context.Lessons.AddAsync(Lesson);
            await _Context.SaveChangesAsync();

            // Act
            var result = await _LessonRepository.GetByIDAsync(1);

            // Assert
            result.Should().NotBeNull();
            result.ID.Should().Be(1);
        }

        [Fact]
        public async Task GetByIDAsync_ShouldReturnNull_WhenLessonDoesNotExist()
        {
            // Assert.
            var _Context = TestDbContextFactory.Create();
            var _LessonRepository = new LessonRepository(_Context);

            // Act.
            var Result = await _LessonRepository.GetByIDAsync(99);

            // Assert.
            Result.Should().BeNull();
        }

        [Fact]
        public async Task GetByIDAsync_ShouldReturnLesson_WhenLessonAndCourseExist()
        {
            // Arrange
            var _Context = TestDbContextFactory.Create();
            var _LessonRepository = new LessonRepository(_Context);

            var Course = new Course
            {
                ID = 1,
                Title = "Title 1",
                Description = "Description 1",
                Price = 450,
                InstructorID = "Instructor 1"
            };
            await _Context.Courses.AddAsync(Course);

            var Lesson = new Lesson
            {
                ID = 1,
                VideoURL = "https://www.youtube.com/watch?v=qKwscM4PNes",
                DurationInMinutes = 60,
                CourseID = 1
            };
            await _Context.Lessons.AddAsync(Lesson);
            await _Context.SaveChangesAsync();

            // Act
            var result = await _LessonRepository.GetByIDAsync(1, 1);

            // Assert
            result.Should().NotBeNull();
            result.CourseID.Should().Be(1);
        }

        [Fact]
        public async Task GetAllAsync_ShouldReturnAllLessons_ForCourse()
        {
            // Arrange
            var _Context = TestDbContextFactory.Create();
            var _LessonRepository = new LessonRepository(_Context);

            var Course = new Course
            {
                ID = 1,
                Title = "Title 1",
                Description = "Description 1",
                Price = 450,
                InstructorID = "Instructor 1"
            };
            await _Context.Courses.AddAsync(Course);

            var Lesson1 = new Lesson
            {
                ID = 1,
                VideoURL = "url1",
                DurationInMinutes = 60,
                CourseID = 1
            };
            var Lesson2 = new Lesson
            {
                ID = 2,
                VideoURL = "url2",
                DurationInMinutes = 70,
                CourseID = 1
            };
            await _Context.Lessons.AddRangeAsync(Lesson1, Lesson2);
            await _Context.SaveChangesAsync();

            // Act
            var result = await _LessonRepository.GetAllAsync(1);

            // Assert
            result.Should().HaveCount(2);
        }

        [Fact]
        public async Task GetAllAsync_ShouldReturnEmptyList_WhenCourseHasNoLessons()
        {
            // Arrange.
            var _Context = TestDbContextFactory.Create();
            var _LessonRepository = new LessonRepository(_Context);

            // Act.
            var Result = await _LessonRepository.GetAllAsync(1);

            // Assert.
            Result.Should().BeEmpty();
        }

        [Fact]
        public async Task FindLessonByLessonIDAsync_ShouldReturnLesson_WhenInstructorOwnsCourse()
        {
            // Arrange
            var _Context = TestDbContextFactory.Create();
            var _LessonRepository = new LessonRepository(_Context);

            var Course = new Course
            {
                ID = 1,
                Title = "Course",
                Description = "Description",
                Price = 200,
                InstructorID = "Instructor 1"
            };
            await _Context.Courses.AddAsync(Course);

            var Lesson = new Lesson
            {
                ID = 1,
                CourseID = 1,
                VideoURL = "url",
                DurationInMinutes = 60
            };
            await _Context.Lessons.AddAsync(Lesson);
            await _Context.SaveChangesAsync();

            // Act
            var result = await _LessonRepository
                .FindLessonByLessonIDAsync("Instructor 1", 1, 1);

            // Assert
            result.Should().NotBeNull();
        }

        [Fact]
        public async Task GetByIDWithAllDetailsAsync_ShouldIncludeCourse_WhenLessonExists()
        {
            var _Context = TestDbContextFactory.Create();
            var _LessonRepository = new LessonRepository(_Context);

            var Instructor = new ApplicationUser
            {
                Id = "Instructor 1",
                FullName = "Ibrahim Hesham Ibrahim"
            };
            await _Context.Instractors.AddAsync(Instructor);

            var Course = new Course
            {
                ID = 1,
                Title = "Course",
                Description = "Description",
                Price = 200,
                InstructorID = Instructor.Id
            };
            await _Context.Courses.AddAsync(Course);

            var Lesson = new Lesson
            {
                ID = 1,
                CourseID = 1,
                DurationInMinutes = 60,
                VideoURL = "url"
            };

            await _Context.Lessons.AddAsync(Lesson);
            await _Context.SaveChangesAsync();

            var result = await _LessonRepository
                .GetByIDWithAllDetailsAsync(1, 1);

            result.Should().NotBeNull();
            result.Course.Should().NotBeNull();
        }

        [Fact]
        public async Task GetAllWithAllDetailsAsync_ShouldReturnAllLessons_ForCourse_WithIncludeCourse()
        {
            // Arrange
            var _Context = TestDbContextFactory.Create();
            var _LessonRepository = new LessonRepository(_Context);

            var Instructor = new ApplicationUser
            {
                Id = "Instructor 1",
                FullName = "Ibrahim Hesham"
            };
            await _Context.Instractors.AddAsync(Instructor);

            var Course = new Course
            {
                ID = 1,
                Title = "Title 1",
                Description = "Description 1",
                Price = 450,
                InstructorID = "Instructor 1"
            };
            await _Context.Courses.AddAsync(Course);

            var Lesson1 = new Lesson
            {
                ID = 1,
                VideoURL = "url1",
                DurationInMinutes = 60,
                CourseID = 1
            };
            var Lesson2 = new Lesson
            {
                ID = 2,
                VideoURL = "url2",
                DurationInMinutes = 70,
                CourseID = 1
            };
            await _Context.Lessons.AddRangeAsync(Lesson1, Lesson2);
            await _Context.SaveChangesAsync();

            // Act
            var Result = await _LessonRepository.GetAllWithAllDetailsAsync(1);

            // Assert
            Result.Should().HaveCount(2);
            Result.All(L => L.Course != null).Should().BeTrue();
        }
    }
}
