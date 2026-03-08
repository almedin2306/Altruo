using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Moq;
using RS1_2024_25.API.Controllers;
using RS1_2024_25.API.DTOs.Report;
using RS1_2024_25.API.Services;
using RS1_2024_25.Tests.Helpers;
using Xunit;

namespace RS1_2024_25.Tests.Controllers;

public class ReportControllerTests
{
    private readonly Mock<ReportService> _mockService;
    private readonly ReportController _controller;

    public ReportControllerTests()
    {
        _mockService = new Mock<ReportService>(null!);
        _controller = new ReportController(_mockService.Object);
    }

    // ───────────────────────── TEST 1 ─────────────────────────
    [Fact]
    public async Task GetOrganizerReport_AuthenticatedOrganizer_ReturnsOk()
    {
        // Arrange – simulate an authenticated organizer with userId = 10
        ControllerTestHelper.SetUser(_controller, userId: 10, role: "Organizer");

        var expected = new OrganizerReportDto
        {
            Summary = new OrganizerSummaryDto
            {
                TotalEvents = 2,
                TotalVolunteers = 5,
                TotalHours = 40
            },
            Events = new List<EventReportDetailDto>()
        };

        _mockService
            .Setup(s => s.GetOrganizerReportAsync(10))
            .ReturnsAsync(expected);

        // Act
        var result = await _controller.GetOrganizerReport();

        // Assert
        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        var report = okResult.Value.Should().BeOfType<OrganizerReportDto>().Subject;

        report.Summary.TotalEvents.Should().Be(2);
        report.Summary.TotalVolunteers.Should().Be(5);
    }

    // ───────────────────────── TEST 2 ─────────────────────────
    [Fact]
    public async Task GetOrganizerReport_NoUserClaim_ReturnsUnauthorized()
    {
        // Arrange – don't set any user claims (empty HttpContext)
        _controller.ControllerContext = new Microsoft.AspNetCore.Mvc.ControllerContext
        {
            HttpContext = new Microsoft.AspNetCore.Http.DefaultHttpContext()
        };

        // Act
        var result = await _controller.GetOrganizerReport();

        // Assert
        result.Should().BeOfType<UnauthorizedObjectResult>();
    }

    // ───────────────────────── TEST 3 ─────────────────────────
    [Fact]
    public async Task GetAdminReport_ReturnsOk_WithPlatformSummary()
    {
        // Arrange
        ControllerTestHelper.SetUser(_controller, userId: 1, role: "Admin");

        var expected = new AdminReportDto
        {
            Summary = new AdminPlatformSummaryDto
            {
                TotalOrganizations = 10,
                TotalVolunteers = 50,
                TotalEvents = 25,
                TotalHoursLogged = 300,
                ActiveEvents = 8,
                CompletedEvents = 15,
                PendingOrganizations = 2
            }
        };

        _mockService
            .Setup(s => s.GetAdminReportAsync())
            .ReturnsAsync(expected);

        // Act
        var result = await _controller.GetAdminReport();

        // Assert
        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        var report = okResult.Value.Should().BeOfType<AdminReportDto>().Subject;

        report.Summary.TotalOrganizations.Should().Be(10);
        report.Summary.ActiveEvents.Should().Be(8);
        report.Summary.PendingOrganizations.Should().Be(2);
    }
}