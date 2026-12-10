namespace FoodieApp.Domain.Entities;

/// <summary>
/// Represents a restaurant in the system.
/// </summary>
public class Restaurant
{
    /// <summary>
    /// Unique identifier for the restaurant (Cosmos DB document id).
    /// </summary>
    public string Id { get; set; } = Guid.NewGuid().ToString();

    /// <summary>
    /// Tenant identifier for multi-tenant support (partition key).
    /// </summary>
    public string TenantId { get; set; } = "default";

    /// <summary>
    /// Name of the restaurant.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Type of cuisine served.
    /// </summary>
    public string Cuisine { get; set; } = string.Empty;

    /// <summary>
    /// Street address of the restaurant.
    /// </summary>
    public string StreetAddress { get; set; } = string.Empty;

    /// <summary>
    /// City of the restaurant.
    /// </summary>
    public string City { get; set; } = string.Empty;

    /// <summary>
    /// State of the restaurant.
    /// </summary>
    public string State { get; set; } = string.Empty;

    /// <summary>
    /// Zip code of the restaurant.
    /// </summary>
    public string ZipCode { get; set; } = string.Empty;

    /// <summary>
    /// Website URL (optional).
    /// </summary>
    public string? Website { get; set; }

    /// <summary>
    /// Restaurant phone number (optional).
    /// </summary>
    public string? PhoneNumber { get; set; }

    /// <summary>
    /// General feedback or notes about the restaurant.
    /// </summary>
    public string FeedbackText { get; set; } = string.Empty;

    /// <summary>
    /// Date and time when the restaurant was created (UTC).
    /// </summary>
    public DateTime CreatedUtc { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Date and time when the restaurant was last updated (UTC).
    /// </summary>
    public DateTime UpdatedUtc { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Indicates whether the restaurant is soft-deleted.
    /// </summary>
    public bool IsDeleted { get; set; }
}
