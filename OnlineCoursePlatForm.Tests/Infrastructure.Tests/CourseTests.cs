using FluentAssertions;
using OnlineCoursesPlatForm.Core.Entities;
using OnlineCoursesPlatForm.Infrastructure.Repositories;

namespace OnlineCoursesPlatForm.Tests.Infrastructure.Tests
{
    public class CourseTests
    {
        [Fact]
        public async Task GetByIDAsync_ShouldReturnCourse_WhenCourseExists()
        {
            // Arrange.
            var _Context = TestDbContextFactory.Create();
            var _CourseRepository = new CourseRepository(_Context);

            var Instructor = new ApplicationUser()
            {
                Id = "Instructor 1",
                FullName = "Ibrahim Hesham Ibrahim",
            };
            await _Context.Instractors.AddAsync(Instructor);

            var Course = new Course()
            {
                ID = 1,
                Title = "Course Title 1",
                Description = "Course Description 1",
                Price = 1000,
                InstructorID = Instructor.Id,
            };
            await _Context.Courses.AddAsync(Course);
            await _Context.SaveChangesAsync();

            // Act.
            var Result = await _CourseRepository.GetByIDAsync(Course.ID);

            // Assert.
            Result.Should().NotBeNull();
            Result.ID.Should().Be(Course.ID);
        }

        [Fact]
        public async Task GetByIDAsync_ShouldReturnNull_WhenCourseDoesNotExist()
        {
            // Arrange.
            var _Context = TestDbContextFactory.Create();
            var _CourseRepository = new CourseRepository(_Context);

            // Act.
            var Result = await _CourseRepository.GetByIDAsync(99);

            // Assert.
            Result.Should().BeNull();
        }

        [Fact]
        public async Task GetByIDWithLessonsAsync_ShouldReturnCourseWithLessons_WhenCourseExists()
        {
            // Arrange.
            var _Context = TestDbContextFactory.Create();
            var _CourseRepository = new CourseRepository(_Context);

            var Instructor = new ApplicationUser()
            {
                Id = "Instructor 1",
                FullName = "Ibrahim Hesham Ibrahim",
            };
            await _Context.Instractors.AddAsync(Instructor);

            var Course = new Course()
            {
                ID = 1,
                Title = "Title 1",
                Description = "Description 1",
                Price = 1000,
                InstructorID = Instructor.Id,
                Lessons = new List<Lesson>()
                {
                    new Lesson()
                    {
                        ID = 1,
                        VideoURL = "URL",
                        DurationInMinutes = 60,
                    },
                },
            };
            await _Context.Courses.AddAsync(Course);
            await _Context.SaveChangesAsync();

            // Act.
            var Result = await _CourseRepository.GetByIDWithLessonsAsync(Course.ID);

            // Assert.
            Result.Should().NotBeNull();
            Result.Lessons.Should().ContainSingle();
            Result.Lessons.First().ID.Should().Be(1);
        }

        [Fact]
        public async Task GetByIDWithLessonsAsync_ShouldReturnNull_WhenCourseDoesNotExist()
        {
            // Arrange.
            var _Context = TestDbContextFactory.Create();
            var _CourseRepository = new CourseRepository(_Context);

            // Act.
            var Result = await _CourseRepository.GetByIDWithLessonsAsync(99);

            // Assert.
            Result.Should().BeNull();
        }

        [Fact]
        public async Task GetAllDetailsByIDAsync_ShouldReturnCourseWithAllDetails_WhenCourseExists()
        {
            // Arrange.
            var _Context = TestDbContextFactory.Create();
            var _CourseRepository = new CourseRepository(_Context);

            var Course = new Course()
            {
                ID = 1,
                Title = "Course Title 1",
                Description = "Course Description 1",
                Price = 1000,
                InstructorID = "Instructor 1",
                Lessons = new List<Lesson>()
                {
                    new Lesson()
                    {
                        ID = 5,
                        VideoURL = "URL",
                        DurationInMinutes = 60,
                    },
                },
                Ratings = new List<Rating>()
                {
                    new Rating()
                    {
                        ID = 10,
                        Stars = 4,
                        Review = "Review 1",
                        StudentID = "Student 1",
                    },
                },
            };

            await _Context.Courses.AddAsync(Course);
            await _Context.SaveChangesAsync();

            // Act.
            var Result = await _CourseRepository.GetAllDetailsByIDAsync(Course.ID);

            // Assert.
            Result.Should().NotBeNull();
            Result.Lessons.Should().NotBeNull();
            Result.Ratings.Should().NotBeNull();
        }

        [Fact]
        public async Task GetAllDetailsByIDAsync_ShouldReturnNull_WhenCourseDoesNotExist()
        {
            // Arrange.
            var _Context = TestDbContextFactory.Create();
            var _CourseRepository = new CourseRepository(_Context);

            // Act.
            var Result = await _CourseRepository.GetAllDetailsByIDAsync(99);

            // Assert.
            Result.Should().BeNull();
        }

        [Fact]
        public async Task GetByTitleAsync_ShouldReturnCourse_WhenTitleExists()
        {
            // Arrange.
            var _Context = TestDbContextFactory.Create();
            var _CourseRepository = new CourseRepository(_Context);

            var Course = new Course()
            {
                ID = 10,
                Title = "Course Title 1",
                Description = "Course Description 1",
                Price = 1000,
                InstructorID = "Instructor 1",
            };

            await _Context.Courses.AddAsync(Course);
            await _Context.SaveChangesAsync();

            // Act.
            var Result = await _CourseRepository.GetByTitleAsync("Course Title 1");

            // Assert.
            Result.Should().NotBeNull();
            Result.ID.Should().Be(10);
        }

        [Fact]
        public async Task GetByTitleAsync_ShouldReturnNull_WhenTitleDoesNotExist()
        {
            // Arrange.
            var _Context = TestDbContextFactory.Create();
            var _CourseRepository = new CourseRepository(_Context);

            // Act.
            var Result = await _CourseRepository.GetByTitleAsync("Course Title 99");

            // Assert.
            Result.Should().BeNull();
        }

        [Fact]
        public async Task GetByTitleWithLessonsAsync_ShouldReturnCourseWithLessons_WhenTitleExists()
        {
            // Arrange.
            var _Context = TestDbContextFactory.Create();
            var _CourseRepository = new CourseRepository(_Context);

            var Course = new Course()
            {
                ID = 10,
                Title = "Course Title 1",
                Description = "Course Description 1",
                Price = 1000,
                InstructorID = "Instructor 1",
                Lessons = new List<Lesson>()
                {
                    new Lesson()
                    {
                        ID = 1,
                        VideoURL = "URL",
                        DurationInMinutes = 60,
                    },
                },
            };

            await _Context.Courses.AddAsync(Course);
            await _Context.SaveChangesAsync();

            // Act.
            var Result = await _CourseRepository.GetByTitleWithLessonsAsync("Course Title 1");

            // Assert.
            Result.Should().NotBeNull();
            Result.Lessons.Should().ContainSingle();
        }

        [Fact]
        public async Task GetAllWithLessonsAsync_ShouldReturnAllCourses_WhenCoursesExist()
        {
            // Arrange.
            var _Context = TestDbContextFactory.Create();
            var _CourseRepository = new CourseRepository(_Context);

            await _Context.Courses.AddRangeAsync(
                new Course
                {
                    ID = 1,
                    Title = "Title 1",
                    Description = "Description 1",
                    InstructorID = "Instructor 1"
                },
                new Course
                {
                    ID = 2,
                    Title = "Title 2",
                    Description = "Description 2",
                    InstructorID = "Instructor 2"
                }
            );
            await _Context.SaveChangesAsync();

            // Act.
            var Result = await _CourseRepository.GetAllWithLessonsAsync();

            // Assert.
            Result.Should().HaveCount(2);
        }

        [Fact]
        public async Task GetAllWithAllDetailsAsync_ShouldReturnAllCoursesWithDetails_WhenCoursesExist()
        {
            // Arrange.
            var _Context = TestDbContextFactory.Create();
            var _CourseRepository = new CourseRepository(_Context);

            await _Context.Courses.AddRangeAsync(
                new Course
                {
                    ID = 1,
                    Title = "Title 1",
                    Description = "Description 1",
                    InstructorID = "Instructor 1"
                },
                new Course
                {
                    ID = 2,
                    Title = "Title 2",
                    Description = "Description 1",
                    InstructorID = "Instructor 2"
                }
            );
            await _Context.SaveChangesAsync();

            // Act.
            var Result = await _CourseRepository.GetAllWithAllDetailsAsync();

            // Assert.
            Result.Should().HaveCount(2);
        }

        [Fact]
        public async Task GetAllCoursesByInstructorIDAsync_ShouldReturnCourses_WhenInstructorExists()
        {
            // Arrange.
            var _Context = TestDbContextFactory.Create();
            var _CourseRepository = new CourseRepository(_Context);

            await _Context.Courses.AddRangeAsync(
                new Course
                {
                    ID = 1,
                    Title = "Title 1",
                    Description = "Description 1",
                    InstructorID = "Instructor 1"
                },
                new Course
                {
                    ID = 2,
                    Title = "Title 2",
                    Description = "Description 2",
                    InstructorID = "Instructor 1"
                }
            );
            await _Context.SaveChangesAsync();

            // Act.
            var Result = await _CourseRepository.GetAllCoursesByInstructorIDAsync("Instructor 1");

            // Assert.
            Result.Should().HaveCount(2);
        }

        [Fact]
        public async Task GetAllCoursesByInstructorIDAsync_ShouldReturnEmptyList_WhenInstructorDoesNotExist()
        {
            // Arrange.
            var _Context = TestDbContextFactory.Create();
            var _CourseRepository = new CourseRepository(_Context);

            // Act.
            var Result = await _CourseRepository.GetAllCoursesByInstructorIDAsync("Instructor 99");

            // Assert.
            Result.Should().BeEmpty();
        }

        [Fact]
        public async Task GetCourseByInstructorIDAndCourseIDAsync_ShouldReturnCourse_WhenCourseExists()
        {
            // Arrange.
            var _Context = TestDbContextFactory.Create();
            var _CourseRepository = new CourseRepository(_Context);

            var Instructor = new ApplicationUser()
            {
                Id = "Instructor 1",
                FullName = "Ibrahim Hesham Ibrahim",
            };
            await _Context.Instractors.AddAsync(Instructor);

            var Course = new Course()
            {
                ID = 1,
                Title = "Title 1",
                Description = "Description 1",
                InstructorID = "Instructor 1"
            };
            await _Context.Courses.AddAsync(Course);
            await _Context.SaveChangesAsync();

            // Act.
            var Result = await _CourseRepository
                .GetCourseByInstructorIDAndCourseIDAsync("Instructor 1", 1);

            // Assert.
            Result.Should().NotBeNull();
        }

        [Fact]
        public async Task DoesCourseIsExistAsync_ShouldReturnTrue_WhenCourseExists()
        {
            // Arrange.
            var _Context = TestDbContextFactory.Create();
            var _CourseRepository = new CourseRepository(_Context);

            var Instructor = new ApplicationUser()
            {
                Id = "Instructor 1",
                FullName = "Ibrahim Hesham Ibrahim",
            };
            await _Context.Instractors.AddAsync(Instructor);

            var Course = new Course()
            {
                ID = 1,
                Title = "Title 1",
                Description = "Description 1",
                InstructorID = "Instructor 1",
            };
            await _Context.Courses.AddAsync(Course);
            await _Context.SaveChangesAsync();

            // Act.
            var Result = await _CourseRepository
                .DoesCourseIsExistAsync("Instructor 1", 1);

            // Assert.
            Result.Should().BeTrue();
        }

        [Fact]
        public async Task DoesCourseIsExistAsync_ShouldReturnFalse_WhenCourseDoesNotExist()
        {
            //Arrange.
            var _Context = TestDbContextFactory.Create();
            var _CourseRepository = new CourseRepository(_Context);
            var Course = new Course()
            {
                ID = 1,
                Title = "Title 1",
                Description = "Description 1",
                Price = 750,
                InstructorID = "Instructor 1",
            };

            await _Context.Courses.AddAsync(Course);
            await _Context.SaveChangesAsync();
            // Act.
            var Result = await _CourseRepository.DoesCourseIsExistAsync(Course.InstructorID, 99);

            // Assert.
            Result.Should().BeFalse();
        }
    }
}