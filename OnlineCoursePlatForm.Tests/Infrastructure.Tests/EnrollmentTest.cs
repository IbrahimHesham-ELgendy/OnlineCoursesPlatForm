using FluentAssertions;
using OnlineCoursesPlatForm.Core.Entities;
using OnlineCoursesPlatForm.Infrastructure.Repositories;

namespace OnlineCoursesPlatForm.Tests.Infrastructure.Tests
{
    public class EnrollmentTest
    {
        [Fact]
        public async Task DoesTheCourseHaveStudentsAsync_ShouldReturnTrue_IfCourseHaveStudents()
        {
            // Arrange.
            var _Context = TestDbContextFactory.Create();
            var _EnrollmentRepository = new EnrollmentRepository(_Context);

            var Course = new Course()
            {
                ID = 1,
                Title = "Title 1",
                Description = "Description 1",
                InstructorID = "Instructor 1"
            };
            await _Context.Courses.AddAsync(Course);

            var Student = new ApplicationUser()
            {
                Id = "Student 1",
                FullName = "Ibrahim Hesham Ibrahim",
            };
            await _Context.Students.AddAsync(Student);

            var Enrollment = new Enrollment()
            {
                ID = 1,
                CourseID = Course.ID,
                StudentID = Student.Id,
            };
            await _Context.Enrollments.AddAsync(Enrollment);
            await _Context.SaveChangesAsync();

            // Act.
            var Result = await _EnrollmentRepository.DoesTheCourseHaveStudentsAsync(Course.ID);

            // Assert.
            Result.Should().BeTrue();
        }

        [Fact]
        public async Task DoesTheCourseHaveStudentsAsync_ShouldReturnFalse_IfCourseHaveNotStudents()
        {
            // Arrange.
            var _Context = TestDbContextFactory.Create();
            var _EnrollmentRepository = new EnrollmentRepository(_Context);

            // Act.
            var Result = await _EnrollmentRepository.DoesTheCourseHaveStudentsAsync(99);

            // Assert.
            Result.Should().BeFalse();
        }

        [Fact]
        public async Task DoesTheStudentEnrollInCourse_ShouldReturnTrue_IfStudentAlreadyEnrolledInCourse()
        {
            // Arrange.
            var _Context = TestDbContextFactory.Create();
            var _EnrollmentRepository = new EnrollmentRepository(_Context);

            var Course = new Course()
            {
                ID = 1,
                Title = "Title 1",
                Description = "Description 1",
                InstructorID = "Instructor 1"
            };
            await _Context.Courses.AddAsync(Course);

            var Student = new ApplicationUser()
            {
                Id = "Student 1",
                FullName = "Ibrahim Hesham Ibrahim",
            };
            await _Context.Students.AddAsync(Student);

            var Enrollment = new Enrollment()
            {
                ID = 1,
                CourseID = Course.ID,
                StudentID = Student.Id,
            };
            await _Context.Enrollments.AddAsync(Enrollment);
            await _Context.SaveChangesAsync();

            // Act.
            var Result = await _EnrollmentRepository.DoesTheStudentEnrollInCourse(Student.Id, Course.ID);

            // Assert.
            Result.Should().BeTrue();
        }

        [Fact]
        public async Task DoesTheStudentEnrollInCourse_ShouldReturnFalse_IfStudentDoesNotEnrollInCourse()
        {
            // Arrange.
            var _Context = TestDbContextFactory.Create();
            var _EnrollmentRepository = new EnrollmentRepository(_Context);

            // Act.
            var Result = await _EnrollmentRepository.DoesTheStudentEnrollInCourse("Student 99", 99);

            // Assert.
            Result.Should().BeFalse();
        }
    }
}
