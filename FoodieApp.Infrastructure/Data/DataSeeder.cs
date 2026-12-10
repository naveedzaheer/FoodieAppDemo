using FoodieApp.Application.Interfaces;
using FoodieApp.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace FoodieApp.Infrastructure.Data;

/// <summary>
/// Seeds sample restaurant data into Cosmos DB for development/demo purposes.
/// </summary>
public class DataSeeder
{
    private readonly IRestaurantRepository _restaurantRepository;
    private readonly ILogger<DataSeeder> _logger;
    private const string DefaultTenantId = "default";

    public DataSeeder(
        IRestaurantRepository restaurantRepository,
        ILogger<DataSeeder> logger)
    {
        _restaurantRepository = restaurantRepository;
        _logger = logger;
    }

    /// <summary>
    /// Seeds sample data if the database is empty.
    /// Idempotent: checks if data exists before seeding.
    /// </summary>
    public async Task SeedAsync()
    {
        try
        {
            _logger.LogInformation("Checking if sample data needs to be seeded...");

            // Check if restaurants already exist (idempotency check)
            var existingRestaurants = await _restaurantRepository.GetAllAsync(DefaultTenantId);
            if (existingRestaurants.Any())
            {
                _logger.LogInformation("Sample data already exists. Skipping seeding.");
                return;
            }

            _logger.LogInformation("No existing data found. Starting data seeding...");

            // Create sample restaurants
            var restaurants = CreateSampleRestaurants();
            var createdRestaurants = new List<Restaurant>();

            foreach (var restaurant in restaurants)
            {
                var created = await _restaurantRepository.CreateAsync(restaurant);
                createdRestaurants.Add(created);
                _logger.LogInformation("Created restaurant: {RestaurantName} ({Cuisine})", restaurant.Name, restaurant.Cuisine);
            }

            _logger.LogInformation("Successfully created {Count} restaurants", createdRestaurants.Count);

            _logger.LogInformation("Successfully seeded {RestaurantCount} restaurants", 
                createdRestaurants.Count);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while seeding sample data");
            throw;
        }
    }

    private List<Restaurant> CreateSampleRestaurants()
    {
        var baseDate = DateTime.UtcNow;

        return new List<Restaurant>
        {
            new()
            {
                Id = Guid.NewGuid().ToString(),
                TenantId = DefaultTenantId,
                Name = "Smokey's BBQ Pit",
                Cuisine = "BBQ",
                StreetAddress = "999 Mercer Street",
                City = "Seattle",
                State = "WA",
                ZipCode = "98109",
                Website = "https://smokeysbbq.example.com",
                PhoneNumber = "(206) 555-0101",
                FeedbackText = "Best BBQ in the Pacific Northwest! Tender brisket and ribs that fall off the bone.",
                CreatedUtc = baseDate.AddDays(-90),
                UpdatedUtc = baseDate.AddDays(-90)
            },
            new()
            {
                Id = Guid.NewGuid().ToString(),
                TenantId = DefaultTenantId,
                Name = "Karachi Spice House",
                Cuisine = "Pakistani",
                StreetAddress = "456 Pike Street",
                City = "Seattle",
                State = "WA",
                ZipCode = "98102",
                Website = "https://karachispice.example.com",
                PhoneNumber = "(206) 555-0102",
                FeedbackText = "Authentic Pakistani flavors! The biryani is aromatic and the kebabs are perfectly spiced.",
                CreatedUtc = baseDate.AddDays(-85),
                UpdatedUtc = baseDate.AddDays(-85)
            },
            new()
            {
                Id = Guid.NewGuid().ToString(),
                TenantId = DefaultTenantId,
                Name = "Taj Mahal Palace",
                Cuisine = "Indian",
                StreetAddress = "321 University Ave",
                City = "Seattle",
                State = "WA",
                ZipCode = "98105",
                Website = "https://tajmahalpalace.example.com",
                PhoneNumber = "(206) 555-0103",
                FeedbackText = "Perfectly spiced butter chicken with fresh naan from the tandoor. Excellent vegetarian options!",
                CreatedUtc = baseDate.AddDays(-80),
                UpdatedUtc = baseDate.AddDays(-80)
            },
            new()
            {
                Id = Guid.NewGuid().ToString(),
                TenantId = DefaultTenantId,
                Name = "Olive Grove Mediterranean",
                Cuisine = "Mediterranean",
                StreetAddress = "234 Westlake Ave",
                City = "Seattle",
                State = "WA",
                ZipCode = "98109",
                Website = "https://olivegrove.example.com",
                PhoneNumber = "(206) 555-0104",
                FeedbackText = "Fresh and healthy Mediterranean cuisine! Creamy hummus and perfectly seasoned lamb.",
                CreatedUtc = baseDate.AddDays(-75),
                UpdatedUtc = baseDate.AddDays(-75)
            },
            new()
            {
                Id = Guid.NewGuid().ToString(),
                TenantId = DefaultTenantId,
                Name = "Starbucks Reserve Roastery",
                Cuisine = "Coffee",
                StreetAddress = "555 1st Avenue",
                City = "Seattle",
                State = "WA",
                ZipCode = "98104",
                Website = "https://starbucksreserve.example.com",
                PhoneNumber = "(206) 555-0105",
                FeedbackText = "Premium coffee experience with expert baristas. The reserve roasts are exceptional!",
                CreatedUtc = baseDate.AddDays(-70),
                UpdatedUtc = baseDate.AddDays(-70)
            },
            new()
            {
                Id = Guid.NewGuid().ToString(),
                TenantId = DefaultTenantId,
                Name = "Golden Crust Bakery",
                Cuisine = "Bakery",
                StreetAddress = "888 Queen Anne Ave N",
                City = "Seattle",
                State = "WA",
                ZipCode = "98109",
                Website = "https://goldencrust.example.com",
                FeedbackText = "Freshly baked goods every morning! The croissants are buttery and flaky perfection.",
                CreatedUtc = baseDate.AddDays(-65),
                UpdatedUtc = baseDate.AddDays(-65)
            },
            new()
            {
                Id = Guid.NewGuid().ToString(),
                TenantId = DefaultTenantId,
                Name = "Istanbul Kebab House",
                Cuisine = "Turkish",
                StreetAddress = "123 Main Street",
                City = "Seattle",
                State = "WA",
                ZipCode = "98101",
                Website = "https://istanbulkebab.example.com",
                FeedbackText = "Authentic Turkish cuisine! The doner is fresh and the baklava is sweet perfection.",
                CreatedUtc = baseDate.AddDays(-60),
               UpdatedUtc = baseDate.AddDays(-60)
            },
            new()
            {
                Id = Guid.NewGuid().ToString(),
                TenantId = DefaultTenantId,
                Name = "Sweet Dreams Ice Cream Parlor",
                Cuisine = "Ice Cream",
                StreetAddress = "777 Capitol Hill",
                City = "Seattle",
                State = "WA",
                ZipCode = "98122",
                Website = "https://sweetdreamsicecream.example.com",
                FeedbackText = "Homemade ice cream with unique flavors! The salted caramel is addictively delicious.",
                CreatedUtc = baseDate.AddDays(-55),
                UpdatedUtc = baseDate.AddDays(-55)
            }
        };
    }
}
