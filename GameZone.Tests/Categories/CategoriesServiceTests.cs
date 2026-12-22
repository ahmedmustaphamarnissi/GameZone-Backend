using Business_Layer;
using Data_Access_Layer;
using GameZoneBack.Controllers;
using Microsoft.AspNetCore.Mvc;
using Models.DTO;
using Moq;

namespace GameZone.Tests.Categories;

public class CategoriesServiceTests
{
    [Fact]
    public async Task GetCategoriesAsync_WhenCategoriesExist_ReturnsCategoriesList()
    {
        // Arrange:
        // Mock<ICategoriesData> creates a fake implementation of ICategoriesData at runtime.
        // This lets us test clsCategories without connecting to SQL Server.
        var mockData = new Mock<ICategoriesData>();
        var expectedCategories = new List<CategoriesDTO>
        {
            new() { CategoryId = 1, CategoryName = "Action", GamesCount = 12 },
            new() { CategoryId = 2, CategoryName = "RPG", GamesCount = 7 }
        };

        // Tell Moq what to return when GetCategoriesAsync() is called on the mock.
        mockData
            .Setup(d => d.GetCategoriesAsync())
            .ReturnsAsync(expectedCategories);

        // Pass mockData.Object (the fake ICategoriesData instance) into the Business Layer.
        var service = new clsCategories(mockData.Object);

        // Act:
        // Call the Business Layer method we actually want to test.
        var result = await service.GetCategoriesAsync();

        // Assert:
        // Verify that the Business Layer returned the expected categories.
        Assert.NotNull(result);
        Assert.Equal(2, result.Count);
        Assert.Equal("Action", result[0].CategoryName);
        Assert.Equal("RPG", result[1].CategoryName);
    }

    [Fact]
    public async Task GetCategoriesAsync_WhenNoCategoriesExist_ReturnsEmptyList()
    {
        // Arrange:
        // Simulate a database table that currently has zero categories.
        var mockData = new Mock<ICategoriesData>();
        mockData
            .Setup(d => d.GetCategoriesAsync())
            .ReturnsAsync(new List<CategoriesDTO>());

        var service = new clsCategories(mockData.Object);

        // Act:
        var result = await service.GetCategoriesAsync();

        // Assert:
        Assert.NotNull(result);
        Assert.Empty(result);
    }

    [Fact]
    public async Task GetCategoriesAsync_WhenDataAccessReturnsNull_ThrowsArgumentException()
    {
        // Arrange:
        // Simulate the failure case handled by clsCategories's business rule:
        // when the data layer returns null, clsCategories throws ArgumentException.
        var mockData = new Mock<ICategoriesData>();
        mockData
            .Setup(d => d.GetCategoriesAsync())
            .ReturnsAsync((List<CategoriesDTO>?)null);

        var service = new clsCategories(mockData.Object);

        // Act & Assert:
        var exception = await Assert.ThrowsAsync<ArgumentException>(
            () => service.GetCategoriesAsync());

        Assert.Equal("Categories are not found", exception.Message);
    }

    [Fact]
    public async Task GetCategoriesAsync_CallsDataAccessExactlyOnce()
    {
        // Arrange:
        var mockData = new Mock<ICategoriesData>();
        mockData
            .Setup(d => d.GetCategoriesAsync())
            .ReturnsAsync(new List<CategoriesDTO>
            {
                new() { CategoryId = 1, CategoryName = "Strategy", GamesCount = 5 }
            });

        var service = new clsCategories(mockData.Object);

        // Act:
        await service.GetCategoriesAsync();

        // Assert:
        // Verify() checks interaction behavior: clsCategories must delegate
        // to ICategoriesData.GetCategoriesAsync() exactly once.
        mockData.Verify(d => d.GetCategoriesAsync(), Times.Once);
    }

    [Fact]
    public async Task CheckIfCategorieExist_PassesCategoryIdToDataAccess_AndReturnsResult()
    {
        // Arrange:
        var mockData = new Mock<ICategoriesData>();
        mockData
            .Setup(d => d.CheckIfCategorieExist(42))
            .ReturnsAsync(true);

        var service = new clsCategories(mockData.Object);

        // Act:
        var exists = await service.CheckIfCategorieExist(42);

        // Assert:
        Assert.True(exists);
        mockData.Verify(d => d.CheckIfCategorieExist(42), Times.Once);
    }

    [Fact]
    public async Task CategoriesController_GetCategoriesAsync_WhenCategoriesExist_ReturnsOkResult()
    {
        // Arrange:
        // Optional controller test showing that injecting ICategoriesService
        // also lets us mock the Business Layer with Moq.
        var mockService = new Mock<ICategoriesService>();
        mockService
            .Setup(s => s.GetCategoriesAsync())
            .ReturnsAsync(new List<CategoriesDTO>
            {
                new() { CategoryId = 1, CategoryName = "Indie", GamesCount = 9 }
            });

        var controller = new CategoriesController(mockService.Object);

        // Act:
        var actionResult = await controller.GetCategoriesAsync();

        // Assert:
        var okResult = Assert.IsType<OkObjectResult>(actionResult);
        var categories = Assert.IsType<List<CategoriesDTO>>(okResult.Value);
        Assert.Single(categories);
        Assert.Equal("Indie", categories[0].CategoryName);
        mockService.Verify(s => s.GetCategoriesAsync(), Times.Once);
    }
}
