using FluentAssertions;
using FoodieApp.Application.DTOs;
using FoodieApp.Application.Validators;
using FoodieApp.Domain.Enums;
using Xunit;

namespace FoodieApp.Tests.Unit.Validators;

public class CreateRestaurantValidatorTests
{
    private readonly CreateRestaurantValidator _validator;

    public CreateRestaurantValidatorTests()
    {
        _validator = new CreateRestaurantValidator();
    }

    [Fact]
    public void Validate_ValidRestaurant_ShouldPass()
    {
        // Arrange
        var dto = new CreateRestaurantDto
        {
            Name = "The Test Restaurant",
            Cuisine = Cuisine.Indian,
            StreetAddress = "123 Main St",
            City = "City",
            State = "State",
            ZipCode = "12345",
            Website = "https://testrestaurant.com"
        };

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void Validate_EmptyName_ShouldFail()
    {
        // Arrange
        var dto = new CreateRestaurantDto
        {
            Name = "",
            Cuisine = Cuisine.Indian,
            StreetAddress = "123 Main St",
            City = "City",
            State = "State",
            ZipCode = "12345"
        };

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Name");
    }

    [Fact]
    public void Validate_InvalidWebsite_ShouldFail()
    {
        // Arrange
        var dto = new CreateRestaurantDto
        {
            Name = "Test",
            Cuisine = Cuisine.Indian,
            StreetAddress = "123 Main St",
            City = "City",
            State = "State",
            ZipCode = "12345",
            Website = "not-a-valid-url"
        };

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Website");
    }

    [Fact]
    public void Validate_NullWebsite_ShouldPass()
    {
        // Arrange
        var dto = new CreateRestaurantDto
        {
            Name = "Test",
            Cuisine = Cuisine.Indian,
            StreetAddress = "123 Main St",
            City = "City",
            State = "State",
            ZipCode = "12345",
            Website = null
        };

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeTrue();
    }
}
