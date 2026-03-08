using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Moq;
using RS1_2024_25.API.DTOs;
using RS1_2024_25.API.Endpoints;
using RS1_2024_25.API.Services;
using Xunit;

namespace RS1_2024_25.Tests.Controllers;

public class DashboardControllerTests
{
    private readonly Mock<DashboardService> _mockService;
    private readonly DashboardController _controller;

    public DashboardControllerTests()
    {
        // DashboardService needs ApplicationDbContext, so we mock the service itself.
        // We pass null! because Moq will intercept method calls anyway.
        _mockService = new Mock<DashboardService>(null!);
        _controller = new DashboardController(_mockService.Object);
    }

    // ───────────────────────── TEST 1 ─────────────────────────
    [Fact]
    public async Task GetCounts_ReturnsOk_WithCorrectCounts()
    {
        // Arrange
        var expected = new DashboardCountsDto
        {
            Organizations = 5,
            Volunteers = 20,
            Events = 10
        };

        _mockService
            .Setup(s => s.GetDashboardCountsAsync())
            .ReturnsAsync(expected);

        // Act
        var result = await _controller.GetCounts();

        // Assert
        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        var dto = okResult.Value.Should().BeOfType<DashboardCountsDto>().Subject;

        dto.Organizations.Should().Be(5);
        dto.Volunteers.Should().Be(20);
        dto.Events.Should().Be(10);
    }

    // ───────────────────────── TEST 2 ─────────────────────────
    [Fact]
    public async Task GetActiveOrganizations_ReturnsOk_WithList()
    {
        // Arrange
        var expected = new List<ActiveOrganizerDto>
        {
            new() { OrganizerName = "Green Org", Email = "org1@test.com", EventCount = 3 },
            new() { OrganizerName = "Edu Org",   Email = "org2@test.com", EventCount = 1 }
        };

        _mockService
            .Setup(s => s.GetActiveOrganizationsAsync())
            .ReturnsAsync(expected);

        // Act
        var result = await _controller.GetActiveOrganizations();

        // Assert
        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        var list = okResult.Value.Should().BeAssignableTo<IEnumerable<ActiveOrganizerDto>>().Subject;
        list.Should().HaveCount(2);
    }

    // ───────────────────────── TEST 3 ─────────────────────────
    [Fact]
    public async Task GetChartData_WithEmptyType_ReturnsBadRequest()
    {
        // Act
        var result = await _controller.GetChartData("");

        // Assert
        result.Should().BeOfType<BadRequestObjectResult>();
    }
}