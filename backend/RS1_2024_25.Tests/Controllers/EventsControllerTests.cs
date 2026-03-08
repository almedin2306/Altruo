using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using RS1_2024_25.API.Controllers;
using RS1_2024_25.API.DTOs.Events;
using RS1_2024_25.Tests.Helpers;
using Xunit;

namespace RS1_2024_25.Tests.Controllers;

public class EventsControllerTests
{
    // ───────────────────────── TEST 1 ─────────────────────────
    [Fact]
    public async Task CreateEvent_AsOrganizer_ReturnsOkWithCreatedEvent()
    {
        // Arrange
        var db = TestDbContextFactory.CreateWithSeedData();
        var controller = new EventsController(db);
        ControllerTestHelper.SetUser(controller, userId: 10, role: "Organizer");

        var dto = new CreateEventDto
        {
            Name = "Beach Cleanup",
            Description = "Cleaning the beach",
            Location = "Neum Beach",
            StartDate = new DateTime(2025, 8, 1, 9, 0, 0),
            EndDate = new DateTime(2025, 8, 1, 15, 0, 0),
            CategoryId = 1
        };

        // Act
        var result = await controller.CreateEvent(dto);

        // Assert
        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        var created = okResult.Value.Should().BeOfType<EventListDto>().Subject;

        created.Name.Should().Be("Beach Cleanup");
        created.Status.Should().Be("active");
        created.OrganizerId.Should().Be(10);
    }

    // ───────────────────────── TEST 2 ─────────────────────────
    [Fact]
    public async Task DeleteEvent_WrongOwner_ReturnsNotFound()
    {
        // Arrange
        var db = TestDbContextFactory.CreateWithSeedData();
        var controller = new EventsController(db);

        // Event 100 belongs to organizer 10, but we authenticate as organizer 11
        ControllerTestHelper.SetUser(controller, userId: 11, role: "Organizer");

        // Act
        var result = await controller.DeleteEvent(100);

        // Assert
        result.Should().BeOfType<NotFoundObjectResult>();
    }

    // ───────────────────────── TEST 3 ─────────────────────────
    [Fact]
    public async Task AssignVolunteerToTask_DuplicateAssignment_ReturnsBadRequest()
    {
        // Arrange
        var db = TestDbContextFactory.CreateWithSeedData();
        var controller = new EventsController(db);
        ControllerTestHelper.SetUser(controller, userId: 10, role: "Organizer");

        // Volunteer 20 is already assigned to task 200 in seed data
        var dto = new AssignVolunteerDto { TaskId = 200, VolunteerId = 20 };

        // Act
        var result = await controller.AssignVolunteerToTask(dto);

        // Assert
        result.Should().BeOfType<BadRequestObjectResult>();
    }
}