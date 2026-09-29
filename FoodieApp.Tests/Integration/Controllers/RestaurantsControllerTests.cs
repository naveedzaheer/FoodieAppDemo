using System.Net;
using System.Net.Http.Json;
using FoodieApp.Application.DTOs;
using FoodieApp.Domain.Enums;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace FoodieApp.Tests.Integration.Controllers;

/// <summary>
/// Integration tests for Restaurants API endpoints.
/// Note: These tests require Cosmos DB emulator to be running.
/// </summary>
public class RestaurantsControllerTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public RestaurantsControllerTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task CreateRestaurant_ValidData_ReturnsCreated()
    {
        // Arrange
        var createDto = new CreateRestaurantDto
        {
            Name = "Integration Test Restaurant",
            Cuisine = Cuisine.Indian,
            StreetAddress = "123 Test Street",
            City = "Seattle",
            State = "WA",
            ZipCode = "98101",
            Website = "https://test.com"
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/restaurants", createDto);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var restaurant = await response.Content.ReadFromJsonAsync<RestaurantDto>();
        restaurant.Should().NotBeNull();
        restaurant!.Name.Should().Be(createDto.Name);
        restaurant.Cuisine.Should().Be(createDto.Cuisine);
    }

    [Fact]
    public async Task GetRestaurant_ExistingId_ReturnsOk()
    {
        // Arrange - Create a restaurant first
        var createDto = new CreateRestaurantDto
        {
            Name = "Get Test Restaurant",
            Cuisine = Cuisine.Indian,
            StreetAddress = "456 Test Ave",
            City = "Seattle",
            State = "WA",
            ZipCode = "98102"
        };
        var createResponse = await _client.PostAsJsonAsync("/api/restaurants", createDto);
        var created = await createResponse.Content.ReadFromJsonAsync<RestaurantDto>();

        // Act
        var response = await _client.GetAsync($"/api/restaurants/{created!.Id}?tenantId=default");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var restaurant = await response.Content.ReadFromJsonAsync<RestaurantDto>();
        restaurant.Should().NotBeNull();
        restaurant!.Id.Should().Be(created.Id);
    }

    [Fact]
    public async Task GetAllRestaurants_ReturnsOk()
    {
        // Act
        var response = await _client.GetAsync("/api/restaurants");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var restaurants = await response.Content.ReadFromJsonAsync<IEnumerable<RestaurantDto>>();
        restaurants.Should().NotBeNull();
    }

    [Fact]
    public async Task UpdateRestaurant_ValidData_ReturnsOk()
    {
        // Arrange - Create a restaurant first
        var createDto = new CreateRestaurantDto
        {
            Name = "Original Name",
            Cuisine = Cuisine.Mediterranean,
            StreetAddress = "789 Test Blvd",
            City = "Seattle",
            State = "WA",
            ZipCode = "98103"
        };
        var createResponse = await _client.PostAsJsonAsync("/api/restaurants", createDto);
        var created = await createResponse.Content.ReadFromJsonAsync<RestaurantDto>();

        var updateDto = new UpdateRestaurantDto
        {
            Name = "Updated Name",
            Cuisine = Cuisine.Turkish,
            StreetAddress = "789 Test Blvd",
            City = "Seattle",
            State = "WA",
            ZipCode = "98103"
        };

        // Act
        var response = await _client.PutAsJsonAsync($"/api/restaurants/{created!.Id}?tenantId=default", updateDto);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var updated = await response.Content.ReadFromJsonAsync<RestaurantDto>();
        updated!.Name.Should().Be("Updated Name");
        updated.Cuisine.Should().Be(Cuisine.Turkish);
    }

    [Fact]
    public async Task DeleteRestaurant_ExistingId_ReturnsNoContent()
    {
        // Arrange - Create a restaurant first
        var createDto = new CreateRestaurantDto
        {
            Name = "To Delete",
            Cuisine = Cuisine.BBQ,
            StreetAddress = "999 Delete St",
            City = "Seattle",
            State = "WA",
            ZipCode = "98104"
        };
        var createResponse = await _client.PostAsJsonAsync("/api/restaurants", createDto);
        var created = await createResponse.Content.ReadFromJsonAsync<RestaurantDto>();

        // Act
        var response = await _client.DeleteAsync($"/api/restaurants/{created!.Id}?tenantId=default");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
    }
}
