# Database Migration Summary

## Changes Made

### 🗑️ Removed
- **Reviews Container** - No longer created in Cosmos DB
- **Review Entity** - Removed from Domain layer
- **Review DTOs** - Removed CreateReviewDto, UpdateReviewDto, ReviewDto
- **Review Validators** - Removed CreateReviewValidator, UpdateReviewValidator
- **Review Repository** - Removed IReviewRepository and ReviewRepository
- **Reviews API** - Removed ReviewsController
- **Reviews UI** - Removed all review-related Blazor pages and services

### ✅ Added to Restaurant Entity
- **RecommendedDishes** - `List<string>` property containing signature dishes
- **FeedbackText** - `string` property containing customer feedback summary

### 🆕 New Tools Created
1. **FoodieApp.DbReset** - C# console utility to reset database
2. **Scripts/Reset-Database.bat** - Windows batch file for easy reset
3. **Scripts/Reset-CosmosDb.ps1** - PowerShell script with REST API reset
4. **Scripts/Reset-CosmosDb-Simple.ps1** - Interactive guide script
5. **Scripts/DATABASE-RESET-GUIDE.md** - Comprehensive reset documentation
6. **Scripts/QUICK-RESET.md** - Quick reference card

### 📝 Updated Documentation
- **README.md** - Updated to reflect new architecture and features
- Removed all review references
- Added database reset instructions
- Updated sample data documentation

## What Happens on Next Run

When you start the API after resetting the database:

1. ✅ `FoodieAppDb` database is created (if doesn't exist)
2. ✅ `Restaurants` container is created with `/tenantId` partition key
3. ✅ NO `Reviews` container is created
4. ✅ 10 sample restaurants are seeded with:
   - Name, cuisine, address, website (existing)
   - **RecommendedDishes** array (NEW)
   - **FeedbackText** string (NEW)
   - Created/Updated timestamps

## Sample Restaurant Data

Each of the 10 seeded restaurants includes:

```json
{
  "id": "...",
  "tenantId": "default-tenant",
  "name": "Bella Italia Trattoria",
  "cuisine": "Italian",
  "address": "123 Main Street, Seattle, WA 98101",
  "website": "https://bellaitalia.example.com",
  "recommendedDishes": [
	"Margherita Pizza",
	"Fettuccine Alfredo",
	"Tiramisu"
  ],
  "feedbackText": "Authentic Italian cuisine in the heart of Seattle. Wood-fired pizzas are exceptional!",
  "createdUtc": "2026-01-15T12:00:00Z",
  "updatedUtc": "2026-01-15T12:00:00Z"
}
```

## How to Reset Your Database

### Method 1: C# Utility (Recommended)
```powershell
dotnet run --project FoodieApp.DbReset
```

### Method 2: Batch File
```cmd
Scripts\Reset-Database.bat
```

### Method 3: Manual via Data Explorer
1. Open: https://localhost:8081/_explorer/index.html
2. Delete `FoodieAppDb` database
3. Restart the API (F5)

### Method 4: PowerShell Script
```powershell
.\Scripts\Reset-CosmosDb-Simple.ps1
```

## Verification Steps

After resetting and restarting the API:

### 1. Check Containers
Navigate to: https://localhost:8081/_explorer/index.html

Expected containers:
- ✅ `Restaurants` (with `/tenantId` partition key)
- ❌ NO `Reviews` container

### 2. Test API
```powershell
# Get all restaurants
$restaurants = Invoke-RestMethod -Uri "https://localhost:7038/api/restaurants" -SkipCertificateCheck

# Verify new properties exist
$restaurants[0].recommendedDishes
$restaurants[0].feedbackText
```

### 3. Test Blazor UI
1. Start both projects (F5 with multiple startup projects)
2. Navigate to Restaurants page
3. Verify:
   - ✅ Recommended dishes shown on cards
   - ✅ Feedback text displayed on details page
   - ❌ No reviews links or pages

## Troubleshooting

### Issue: Old containers still exist
**Solution:** Manually delete via Data Explorer or run `dotnet run --project FoodieApp.DbReset`

### Issue: Sample data missing new properties
**Solution:** Database wasn't reset. Delete database and restart API.

### Issue: Build errors referencing Review types
**Solution:** Clean and rebuild solution:
```powershell
dotnet clean
dotnet build
```

### Issue: Blazor UI shows errors
**Solution:** Ensure both API and UI projects are running. Check console for correct ports.

## Technical Details

### Database Initialization
Location: `FoodieApp.Infrastructure/ServiceCollectionExtensions.cs`
- Method: `InitializeCosmosDbAsync()`
- Only creates `Restaurants` container
- Reviews container creation code removed

### Data Seeding
Location: `FoodieApp.Infrastructure/Data/DataSeeder.cs`
- Method: `SeedAsync()`
- Creates 10 restaurants with all new properties
- All review seeding code removed

### API Startup
Location: `FoodieApp.Api/Program.cs`
- Calls `InitializeCosmosDbAsync()` on startup
- Calls `DataSeeder.SeedAsync()` in Development only

## Files Modified

### Core Changes
- `FoodieApp.Domain/Entities/Restaurant.cs` - Added properties
- `FoodieApp.Application/DTOs/*.cs` - Updated restaurant DTOs
- `FoodieApp.Api/Controllers/RestaurantsController.cs` - Updated mapping
- `FoodieApp.Infrastructure/ServiceCollectionExtensions.cs` - Removed Reviews container
- `FoodieApp.Infrastructure/Data/DataSeeder.cs` - Updated sample data
- `FoodieApp.BlazorUI/**/*.razor` - Updated UI components

### Files Removed
- All Review-related entities, DTOs, validators, repositories, controllers
- All Review-related UI pages and services
- All Review-related tests

### Files Added
- `FoodieApp.DbReset/Program.cs`
- `FoodieApp.DbReset/FoodieApp.DbReset.csproj`
- `Scripts/Reset-Database.bat`
- `Scripts/Reset-CosmosDb.ps1`
- `Scripts/Reset-CosmosDb-Simple.ps1`
- `Scripts/DATABASE-RESET-GUIDE.md`
- `Scripts/QUICK-RESET.md`

## Next Steps

1. ✅ Run database reset utility
2. ✅ Start FoodieApp.Api (F5)
3. ✅ Verify containers in Data Explorer
4. ✅ Start FoodieApp.BlazorUI
5. ✅ Test restaurant CRUD operations
6. ✅ Verify new properties display correctly

---

**Migration Complete! 🎉**

Your Cosmos DB is now configured for the restaurant-only architecture with enhanced restaurant metadata (recommended dishes and feedback).
