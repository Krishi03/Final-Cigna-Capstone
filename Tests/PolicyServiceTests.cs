using Xunit;
using Moq;
using System.Collections.Generic;
using System.Threading.Tasks;
using InsuranceAPI.Services;
using InsuranceAPI.Repositories;
using InsuranceAPI.Models;

namespace InsuranceAPI.Tests
{
    public class PolicyServiceTests
    {
        private readonly Mock<IPolicyRepository> _mockRepo;
        private readonly PolicyService _service;

        public PolicyServiceTests()
        {
            _mockRepo = new Mock<IPolicyRepository>();
            _service = new PolicyService(_mockRepo.Object);
        }

        [Fact]
        public async Task GetPolicies_ReturnsPoliciesForUser()
        {
            // Arrange
            var userId = "abc123";
            var expected = new List<Policy>
            {
                new Policy { PolicyId = 1, UserId = userId },
                new Policy { PolicyId = 2, UserId = userId }
            };

            _mockRepo
                .Setup(r => r.GetPoliciesByUserAsync(userId))
                .ReturnsAsync(expected);

            // Act
            var result = await _service.GetPolicies(userId);

            // Assert
            Assert.Equal(expected, result);
            _mockRepo.Verify(r => r.GetPoliciesByUserAsync(userId), Times.Once);
        }

        [Fact]
        public async Task GetPolicy_ReturnsCorrectPolicy()
        {
            // Arrange
            var policy = new Policy { PolicyId = 10, UserId = "u1" };

            _mockRepo
                .Setup(r => r.GetPolicyAsync(10))
                .ReturnsAsync(policy);

            // Act
            var result = await _service.GetPolicy(10);

            // Assert
            Assert.Equal(policy, result);
            _mockRepo.Verify(r => r.GetPolicyAsync(10), Times.Once);
        }

        [Fact]
        public async Task AddPolicy_CallsRepositoryOnce()
        {
            // Arrange
            var policy = new Policy { PolicyId = 5, UserId = "u5" };

            _mockRepo
                .Setup(r => r.AddPolicyAsync(policy))
                .Returns(Task.CompletedTask);

            // Act
            await _service.AddPolicy(policy);

            // Assert
            _mockRepo.Verify(r => r.AddPolicyAsync(policy), Times.Once);
        }

        [Fact]
        public async Task UpdatePolicy_CallsRepositoryOnce()
        {
            // Arrange
            var policy = new Policy { PolicyId = 7, UserId = "u7" };

            _mockRepo
                .Setup(r => r.UpdatePolicyAsync(policy))
                .Returns(Task.CompletedTask);

            // Act
            await _service.UpdatePolicy(policy);

            // Assert
            _mockRepo.Verify(r => r.UpdatePolicyAsync(policy), Times.Once);
        }
    }
}