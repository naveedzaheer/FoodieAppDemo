using FoodieApp.Domain.Enums;

namespace FoodieApp.BlazorUI.Models;

public class RestaurantDto
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public Cuisine Cuisine { get; set; }
    public string StreetAddress { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public string ZipCode { get; set; } = string.Empty;
    public string? Website { get; set; }
    public string FeedbackText { get; set; } = string.Empty;
    public DateTime CreatedUtc { get; set; }
    public DateTime UpdatedUtc { get; set; }
}

public class CreateRestaurantDto
{
    public string Name { get; set; } = string.Empty;
    public Cuisine Cuisine { get; set; }
    public string StreetAddress { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public string ZipCode { get; set; } = string.Empty;
    public string? Website { get; set; }
    public string FeedbackText { get; set; } = string.Empty;
}

public class UpdateRestaurantDto
{
    public string Name { get; set; } = string.Empty;
    public Cuisine Cuisine { get; set; }
    public string StreetAddress { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public string ZipCode { get; set; } = string.Empty;
    public string? Website { get; set; }
    public string FeedbackText { get; set; } = string.Empty;
}
