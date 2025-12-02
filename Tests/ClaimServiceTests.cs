using Xunit;
using Moq;
using System.Collections.Generic;
using System.Threading.Tasks;
using InsuranceAPI.Services;
using InsuranceAPI.Repositories;
using InsuranceAPI.Models;

namespace InsuranceAPI.Tests.Services
{
    public class ClaimServiceTests
    {
        private readonly Mock<IClaimRepository> _mockRepo;
        private readonly ClaimService _service;

        public ClaimServiceTests()
        {
            _mockRepo = new Mock<IClaimRepository>();
            _service = new ClaimService(_mockRepo.Object);
        }

        [Fact]
        public async Task GetClaims_ReturnsClaimsForUser()
        {
            // Arrange
            var userId = "user123";
            var expected = new List<Claim>
            {
                new Claim { ClaimId = 1, UserId = userId },
                new Claim { ClaimId = 2, UserId = userId }
            };

            _mockRepo
                .Setup(r => r.GetClaimsByUserAsync(userId))
                .ReturnsAsync(expected);

            // Act
            var result = await _service.GetClaims(userId);

            // Assert
            Assert.Equal(expected, result);
            _mockRepo.Verify(r => r.GetClaimsByUserAsync(userId), Times.Once);
        }

        [Fact]
        public async Task GetClaim_ReturnsCorrectClaim()
        {
            // Arrange
            var claim = new Claim { ClaimId = 10, UserId = "u1" };

            _mockRepo
                .Setup(r => r.GetClaimAsync(10))
                .ReturnsAsync(claim);

            // Act
            var result = await _service.GetClaim(10);

            // Assert
            Assert.Equal(claim, result);
            _mockRepo.Verify(r => r.GetClaimAsync(10), Times.Once);
        }

        [Fact]
        public async Task AddClaim_CallsRepositoryOnce()
        {
            // Arrange
            var claim = new Claim { ClaimId = 3, UserId = "u3" };

            _mockRepo
                .Setup(r => r.AddClaimAsync(claim))
                .Returns(Task.CompletedTask);

            // Act
            await _service.AddClaim(claim);

            // Assert
            _mockRepo.Verify(r => r.AddClaimAsync(claim), Times.Once);
        }


        [Fact]
        public async Task UpdateClaim_CallsRepositoryOnce()
        {
            // Arrange
            var claim = new Claim { ClaimId = 4, UserId = "u4" };

            _mockRepo
                .Setup(r => r.UpdateClaimAsync(claim))
                .Returns(Task.CompletedTask);

            // Act
            await _service.UpdateClaim(claim);

            // Assert
            _mockRepo.Verify(r => r.UpdateClaimAsync(claim), Times.Once);
        }


        [Fact]
        public async Task DeleteClaim_DeletesWhenClaimExists()
        {
            // Arrange
            var claim = new Claim { ClaimId = 20, UserId = "u1" };

            _mockRepo.Setup(r => r.GetClaimAsync(20)).ReturnsAsync(claim);
            _mockRepo.Setup(r => r.DeleteClaimAsync(claim)).Returns(Task.CompletedTask);

            // Act
            await _service.DeleteClaim(20);

            // Assert
            _mockRepo.Verify(r => r.DeleteClaimAsync(claim), Times.Once);
        }

        [Fact]
        public async Task DeleteClaim_DoesNothingWhenClaimNotFound()
        {
            // Arrange
            _mockRepo.Setup(r => r.GetClaimAsync(99)).ReturnsAsync((Claim)null);

            // Act
            await _service.DeleteClaim(99);

            // Assert
            _mockRepo.Verify(r => r.DeleteClaimAsync(It.IsAny<Claim>()), Times.Never);
        }
    }
}