using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using RS1_2024_25.API.Controllers;
using RS1_2024_25.API.DTOs;
using RS1_2024_25.Tests.Helpers;
using Xunit;

namespace RS1_2024_25.Tests.Controllers;

public class OrganizersControllerTests
{
    // ───────────────────────── TEST 1 ─────────────────────────
    [Fact]
    public async Task GetAllOrganizers_ReturnsPagedResult_WithCorrectCount()
    {
        // Arrange
        var db = TestDbContextFactory.CreateWithSeedData();
        var controller = new OrganizersController(db);

        // Act
        var result = await controller.GetAllOrganizers(page: 1, pageSize: 10);

        // Assert
        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        var paged = okResult.Value.Should().BeOfType<OrganizerPagedResultDto>().Subject;

        // Seed has 2 organizers (Id 10 and 11)
        paged.TotalCount.Should().Be(2);
        paged.Data.Should().HaveCount(2);
        paged.CurrentPage.Should().Be(1);
    }

    // ───────────────────────── TEST 2 ─────────────────────────
    [Fact]
    public async Task UpdateOrganizer_WithValidId_ReturnsNoContent()
    {
        // Arrange
        var db = TestDbContextFactory.CreateWithSeedData();
        var controller = new OrganizersController(db);

        var updateDto = new OrganizerUpdateDto
        {
            OrganizerName = "Updated Name",
            City = "Banja Luka",
            PhoneNumber = "+38765555555",
            Status = "approved"
        };

        // Act
        var result = await controller.UpdateOrganizer(10, updateDto);

        // Assert
        result.Should().BeOfType<NoContentResult>();

        // Verify DB was updated
        var updated = db.AppUsers.Find(10) as RS1_2024_25.API.Data.Models.Organizer;
        updated!.OrganizerName.Should().Be("Updated Name");
        updated.City.Should().Be("Banja Luka");
    }

    // ───────────────────────── TEST 3 ─────────────────────────
    [Fact]
    public async Task DeleteOrganizer_WithInvalidId_ReturnsNotFound()
    {
        // Arrange
        var db = TestDbContextFactory.CreateWithSeedData();
        var controller = new OrganizersController(db);

        // Act
        var result = await controller.DeleteOrganizer(999);

        // Assert
        result.Should().BeOfType<NotFoundObjectResult>();
    }
}