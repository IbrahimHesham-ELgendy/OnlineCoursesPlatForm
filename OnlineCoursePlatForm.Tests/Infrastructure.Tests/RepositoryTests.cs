using FluentAssertions;
using OnlineCoursesPlatForm.Core.Entities;
using OnlineCoursesPlatForm.Infrastructure.Repositories;

namespace OnlineCoursesPlatForm.Tests.Infrastructure.Tests
{
    public class RepositoryTests
    {
        [Fact]
        public async Task GetByIDAsync_ShouldReturnEntity()
        {
            // Arrange.
            var _Context = TestDbContextFactory.Create();
            var _CourseRepository = new Repository<Course>(_Context);

            var Course = new Course()
            {
                ID = 1,
                Title = "Title 1",
                Description = "Description 1",
                InstructorID = "Instructor 1",
            };
            await _CourseRepository.AddAsync(Course);
            await _Context.SaveChangesAsync();

            // Act.
            var Result = await _CourseRepository.GetByIDAsync(Course.ID);

            // Assert.
            Result.Should().NotBeNull();
            Result.InstructorID.Should().Be(Course.InstructorID);
        }

        [Fact]
        public async Task GetAllAsync_ShouldReturnAllEntities()
        {
            // Arrange.
            var _Context = TestDbContextFactory.Create();
            var _CourseRepository = new Repository<Course>(_Context);

            var Course1 = new Course()
            {
                ID = 1,
                Title = "Title 1",
                Description = "Description 1",
                InstructorID = "Instructor 1",
            };
            var Course2 = new Course()
            {
                ID = 2,
                Title = "Title 2",
                Description = "Description 2",
                InstructorID = "Instructor 1",
            };
            await _Context.Courses.AddRangeAsync(Course1, Course2);
            await _Context.SaveChangesAsync();

            // Act.
            var Result = await _CourseRepository.GetAllAsync();

            // Assert.
            Result.Should().NotBeNull();
            Result.Should().HaveCount(2);
        }

        [Fact]
        public async Task FirstOrDefaultAsync_ShouldReturnEntity_WhenPredicateMatches()
        {
            // Arrange
            var _Context = TestDbContextFactory.Create();
            var _CourseRepository = new CourseRepository(_Context);

            var Course1 = new Course()
            {
                ID = 1,
                Title = "C# Course",
                Description = "Learn C#",
                InstructorID = "Instructor 1"
            };
            var Course2 = new Course()
            {
                ID = 2,
                Title = "Java Course",
                Description = "Learn Java",
                InstructorID = "Instructor 2"
            };
            await _Context.Courses.AddRangeAsync(Course1, Course2);
            await _Context.SaveChangesAsync();

            // Act
            var Result = await _CourseRepository
                .FirstOrDefaultAsync(C => C.Title == "C# Course");

            // Assert
            Result.Should().NotBeNull();
            Result.ID.Should().Be(1);
        }

        [Fact]
        public async Task FirstOrDefaultAsync_ShouldReturnNull_WhenPredicateDoesNotMatch()
        {
            // Arrange.
            var _Context = TestDbContextFactory.Create();
            var _CourseRepository = new CourseRepository(_Context);

            var Course = new Course()
            {
                ID = 1,
                Title = "C# Course",
                Description = "Learn C#",
                InstructorID = "Instructor 1"
            };
            await _Context.Courses.AddAsync(Course);
            await _Context.SaveChangesAsync();

            // Act.
            var Result = await _CourseRepository
                .FirstOrDefaultAsync(C => C.Title == "Python");

            // Assert.
            Result.Should().BeNull();
        }

        [Fact]
        public async Task FindAsync_ShouldReturnEntities_WhenPredicateMatches()
        {
            // Arrange
            var _Context = TestDbContextFactory.Create();
            var _CourseRepository = new CourseRepository(_Context);

            await _Context.Courses.AddRangeAsync(
                new Course
                {
                    ID = 1,
                    Title = "C# Course",
                    Description = "Learn C#",
                    InstructorID = "Instructor 1"
                },
                new Course
                {
                    ID = 2,
                    Title = "ASP.NET Course",
                    Description = "Learn ASP.NET",
                    InstructorID = "Instructor 1"
                },
                new Course
                {
                    ID = 3,
                    Title = "Java Course",
                    Description = "Learn Java",
                    InstructorID = "Instructor 2"
                }
            );

            await _Context.SaveChangesAsync();

            // Act
            var Result = await _CourseRepository
                .FindAsync(C => C.InstructorID == "Instructor 1");

            // Assert
            Result.Should().HaveCount(2);
        }

        [Fact]
        public async Task FindAsync_ShouldReturnEmptyList_WhenPredicateDoesNotMatch()
        {
            // Arrange.
            var _Context = TestDbContextFactory.Create();
            var _CourseRepository = new CourseRepository(_Context);

            await _Context.Courses.AddAsync(new Course
            {
                ID = 1,
                Title = "C# Course",
                Description = "Learn C#",
                InstructorID = "Instructor 1"
            });
            await _Context.SaveChangesAsync();

            // Act.
            var Result = await _CourseRepository
                .FindAsync(C => C.InstructorID == "Instructor 99");

            // Assert.
            Result.Should().BeEmpty();
        }

        [Fact]
        public async Task AddAsync_ShouldAddEntity()
        {
            // Arrange.
            var _Context = TestDbContextFactory.Create();
            var _CourseRepository = new Repository<Course>(_Context);

            var Course = new Course()
            {
                ID = 1,
                Title = "Title 1",
                Description = "Description 1",
                InstructorID = "Instructor 1",
            };
            await _CourseRepository.AddAsync(Course);
            await _Context.SaveChangesAsync();

            // Assert.
            _Context.Courses.Should().HaveCount(1);
        }

        [Fact]
        public async void Update_ShouldUpdateEntity()
        {
            // Arrange.
            var _Context = TestDbContextFactory.Create();
            var _CourseRepository = new Repository<Course>(_Context);

            var Course = new Course()
            {
                ID = 1,
                Title = "Title 1",
                Description = "Description 1",
                InstructorID = "Instructor 1",
            };
            await _CourseRepository.AddAsync(Course);
            await _Context.SaveChangesAsync();

            // Act.
            Course.Title = "Updated Title";
            _CourseRepository.Update(Course);
            await _Context.SaveChangesAsync();

            // Assert.
            Course.Title.Should().Be("Updated Title");
        }

        [Fact]
        public async void Delete_ShouldDeleteEntity()
        {
            // Arrange.
            var _Context = TestDbContextFactory.Create();
            var _CourseRepository = new Repository<Course>(_Context);

            var Course = new Course()
            {
                ID = 1,
                Title = "Title 1",
                Description = "Description 1",
                InstructorID = "Instructor 1",
            };
            await _CourseRepository.AddAsync(Course);
            await _Context.SaveChangesAsync();

            // Act.
            _CourseRepository.Delete(Course);
            await _Context.SaveChangesAsync();

            // Assert.
            _Context.Courses.Should().BeEmpty();
        }
    }
}
