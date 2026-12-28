using Microsoft.AspNetCore.Mvc;
using NSubstitute;
using ScraperApi.Controllers;
using ScraperApi.Models;
using ScraperApi.Repositories;
using Xunit;

namespace ScraperApi.Tests;

public sealed class GamesControllerTests
{
    [Fact]
    public async Task GetPaged_RejectsPageBelowOne()
    {
        var controller = CreateController();

        var result = await controller.GetPaged(page: 0, pageSize: 20);

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task GetPaged_RejectsPageSizeOutsideRange()
    {
        var controller = CreateController();

        var result = await controller.GetPaged(page: 1, pageSize: 101);

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task GetPaged_ReturnsPaginationMetadataAndItems()
    {
        var repository = Substitute.For<IGameRepository>();
        var items = new[]
        {
            new GameListing { SourceId = 10, Title = "Ten" },
            new GameListing { SourceId = 11, Title = "Eleven" }
        };
        repository
            .GetPagedAsync(2, 2, "Action", 20m)
            .Returns((items, 5L));
        var controller = new GamesController(repository);

        var result = await controller.GetPaged(2, 2, "Action", 20m);

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.NotNull(ok.Value);
        await repository.Received(1).GetPagedAsync(2, 2, "Action", 20m);
    }

    [Fact]
    public async Task GetBySourceId_ReturnsNotFoundForMissingListing()
    {
        var repository = Substitute.For<IGameRepository>();
        repository.GetBySourceIdAsync(404).Returns((GameListing?)null);
        var controller = new GamesController(repository);

        var result = await controller.GetBySourceId(404);

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task GetBySourceId_ReturnsFoundListing()
    {
        var repository = Substitute.For<IGameRepository>();
        var listing = new GameListing { SourceId = 7, Title = "Seven" };
        repository.GetBySourceIdAsync(7).Returns(listing);
        var controller = new GamesController(repository);

        var result = await controller.GetBySourceId(7);

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Same(listing, ok.Value);
    }

    private static GamesController CreateController()
    {
        return new GamesController(Substitute.For<IGameRepository>());
    }
}
