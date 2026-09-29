using FoodieApp.Domain.Enums;

namespace FoodieApp.Application.DTOs;

/// <summary>
/// DTO for updating an existing restaurant.
/// </summary>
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
