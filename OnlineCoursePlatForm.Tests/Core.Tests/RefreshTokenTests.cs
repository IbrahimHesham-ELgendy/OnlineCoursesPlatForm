using FluentAssertions;
using OnlineCoursesPlatForm.Core.Entities;
namespace OnlineCoursesPlatForm.Tests.Core.Tests
{
    public class RefreshTokenTests
    {
        [Fact]
        public void IsExpired_ShouldReturnTrue_WhenExpired()
        {
            // Arrange.
            var RefreshToken = new RefreshToken()
            {
                ExpiresOn = DateTime.UtcNow.AddDays(-1),
            };

            // Assert.
            RefreshToken.IsExpired.Should().BeTrue();
        }

        [Fact]
        public void IsExpired_ShouldReturnFalse_WhenNotExpired()
        {
            // Arrange.
            var RefreshToken = new RefreshToken()
            {
                ExpiresOn = DateTime.UtcNow.AddDays(1),
            };

            // Assert.
            RefreshToken.IsExpired.Should().BeFalse();
        }

        [Fact]
        public void IsActive_ShouldReturnTrue_WhenNotRevokedAndNotExpired()
        {
            // Arrange.
            var RefreshToken = new RefreshToken()
            {
                ExpiresOn = DateTime.UtcNow.AddDays(1),
                RevokedOn = null,
            };

            // Assert.
            RefreshToken.IsActive.Should().BeTrue();
        }

        [Fact]
        public void IsActive_ShouldReturnFalse_WhenRevokedAndNotExpired()
        {
            // Arrange.
            var RefreshToken = new RefreshToken()
            {
                ExpiresOn = DateTime.UtcNow.AddDays(1),
                RevokedOn = DateTime.UtcNow,
            };

            // Assert.
            RefreshToken.IsActive.Should().BeFalse();
        }
    }
}
