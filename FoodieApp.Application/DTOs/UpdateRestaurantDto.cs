namespace FoodieApp.Application.DTOs;

/// <summary>
/// DTO for updating an existing restaurant.
/// </summary>
public class UpdateRestaurantDto
{
    public string Name { get; set; } = string.Empty;
    public string Cuisine { get; set; } = string.Empty;
    public string StreetAddress { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public string ZipCode { get; set; } = string.Empty;
    public string? Website { get; set; }
    public string? PhoneNumber { get; set; }
    public string FeedbackText { get; set; } = string.Empty;
}
