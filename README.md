# FoodieApp - Restaurant Discovery Platform

A modern full-stack web application for discovering and managing restaurants, built with Blazor WebAssembly, ASP.NET Core, and Azure Cosmos DB.

## 🏗️ Architecture

This application follows **Clean Architecture** principles with clear separation of concerns:

- **Domain Layer** - Core business entities (Restaurant)
- **Application Layer** - Business contracts, DTOs, validators, repository interfaces
- **Infrastructure Layer** - Data access implementations using Cosmos DB
- **API Layer** - RESTful controllers, middleware, configuration
- **UI Layer** - Blazor WebAssembly frontend for interactive user experience

## 🛠️ Technology Stack

### Frontend
- **Blazor WebAssembly (.NET 10)** - C# in the browser
- **Bootstrap 5** - Responsive UI framework
- **HttpClient** - API communication

### Backend
- **.NET 9.0** - Modern C# and ASP.NET Core
- **Azure Cosmos DB** - NoSQL database for scalable data storage
- **FluentValidation** - Input validation
- **Swagger/OpenAPI** - API documentation

### Testing & Utilities
- **xUnit** - Unit and integration testing
- **FluentAssertions** - Expressive test assertions
- **FoodieApp.DbReset** - Database reset utility

## 📋 Prerequisites

1. **Azure Cosmos DB Emulator** (for local development)
   - Download: https://aka.ms/cosmosdb-emulator
   - Default endpoint: `https://localhost:8081`
   - Default key is pre-configured in `appsettings.json`

2. **.NET 9 SDK**
   - Download: https://dotnet.microsoft.com/download/dotnet/9.0

3. **.NET 10 SDK** (for Blazor UI)
   - Download: https://dotnet.microsoft.com/download/dotnet/10.0

4. **IDE** (optional but recommended)
   - Visual Studio 2026+ or Visual Studio Code

## 🚀 Getting Started

### Step 1: Start Cosmos DB Emulator

```powershell
# The emulator should be running on https://localhost:8081
# You can verify by opening the Data Explorer in your browser
```

### Step 2: Clone and Build

```powershell
cd C:\NZ\Samples\FoodieAppDemo
dotnet restore
dotnet build
```

### Step 3: Run the Application

#### Option A: Visual Studio (Recommended)
1. Set **Multiple Startup Projects**:
   - Right-click solution → **Properties**
   - Set both `FoodieApp.Api` and `FoodieApp.BlazorUI` to **Start**
2. Press `F5`

#### Option B: Command Line

**Terminal 1 - API:**
```powershell
cd FoodieApp.Api
dotnet run
```

**Terminal 2 - Blazor UI:**
```powershell
cd FoodieApp.BlazorUI
dotnet run
```

The API will start and automatically:
- Create the `FoodieAppDb` database if it doesn't exist
- Create the `Restaurants` container with `/tenantId` partition key
- Seed 10 sample restaurants with recommended dishes and feedback (Development mode only)

### Step 4: Access the Application

- **Blazor UI**: Check console output for URL (typically `https://localhost:7xxx`)
- **API**: `https://localhost:7038`
- **Swagger UI**: `https://localhost:7038` (root, in Development mode)
- **Cosmos DB Explorer**: `https://localhost:8081/_explorer/index.html`

## 🗃️ Database Reset

After recent changes, you may need to reset your database to remove the old `Reviews` container and update restaurant data with new properties (`RecommendedDishes` and `FeedbackText`).

### Quick Reset (30 seconds)

```powershell
# Run the database reset utility
dotnet run --project FoodieApp.DbReset
```

Then press `F5` to restart the API - Done! ✅

### Alternative Reset Methods

See detailed instructions in:
- **[Database Reset Guide](./Scripts/DATABASE-RESET-GUIDE.md)** - Comprehensive reset options
- **[Quick Reset Reference](./Scripts/QUICK-RESET.md)** - Fast commands
- **Or run:** `.\Scripts\Reset-Database.bat` (Windows)
- **Or manual:** Delete `FoodieAppDb` via https://localhost:8081/_explorer/index.html

## 📡 API Endpoints

### Restaurants

| Method | Endpoint | Description |
|--------|----------|-------------|
| `GET` | `/api/restaurants` | Get all restaurants |
| `GET` | `/api/restaurants/{id}?tenantId=default` | Get restaurant by ID |
| `POST` | `/api/restaurants` | Create a new restaurant |
| `PUT` | `/api/restaurants/{id}?tenantId=default` | Update a restaurant |
| `DELETE` | `/api/restaurants/{id}?tenantId=default` | Delete a restaurant |

## 💡 Example API Calls

### Create a Restaurant (PowerShell)

```powershell
$restaurant = @{
	name = "The Italian Corner"
	cuisine = "Italian"
	address = "123 Main Street, Seattle, WA 98101"
	website = "https://italiancorner.com"
	recommendedDishes = @("Margherita Pizza", "Fettuccine Alfredo", "Tiramisu")
	feedbackText = "Authentic Italian cuisine with excellent wood-fired pizzas!"
} | ConvertTo-Json

Invoke-RestMethod -Uri "https://localhost:7038/api/restaurants" `
	-Method POST `
	-Body $restaurant `
	-ContentType "application/json" `
	-SkipCertificateCheck
```

### Create a Restaurant (curl)

```bash
curl -X POST https://localhost:7038/api/restaurants \
  -H "Content-Type: application/json" \
  -d '{
	"name": "The Italian Corner",
	"cuisine": "Italian",
	"address": "123 Main Street, Seattle, WA 98101",
	"website": "https://italiancorner.com",
	"recommendedDishes": ["Margherita Pizza", "Fettuccine Alfredo", "Tiramisu"],
	"feedbackText": "Authentic Italian cuisine with excellent wood-fired pizzas!"
  }' \
  --insecure
```

### Get All Restaurants

```powershell
Invoke-RestMethod -Uri "https://localhost:7038/api/restaurants" `
	-SkipCertificateCheck
```

## 🧪 Running Tests

### Run All Tests

```powershell
cd FoodieApp.Tests
dotnet test
```

### Run Unit Tests Only

```powershell
dotnet test --filter "FullyQualifiedName~Unit"
```

### Run Integration Tests Only

**Note:** Integration tests require the Cosmos DB emulator to be running.

```powershell
dotnet test --filter "FullyQualifiedName~Integration"
```

## 🗄️ Database Schema

### Restaurants Container

- **Partition Key:** `/tenantId`
- **Throughput:** 400 RU/s

```json
{
  "id": "guid",
  "tenantId": "default-tenant",
  "name": "Restaurant Name",
  "cuisine": "Cuisine Type",
  "address": "Full Address",
  "website": "https://example.com",
  "recommendedDishes": ["Dish 1", "Dish 2", "Dish 3"],
  "feedbackText": "Customer feedback and reviews summary",
  "createdUtc": "2026-01-15T10:30:00Z",
  "updatedUtc": "2026-01-15T10:30:00Z"
}
```

### Sample Data

After seeding, you'll have 10 restaurants with diverse cuisines:

| Restaurant | Cuisine | Sample Dishes |
|-----------|---------|--------------|
| Bella Italia Trattoria | Italian | Margherita Pizza, Fettuccine Alfredo, Tiramisu |
| Sakura Sushi House | Japanese | Omakase, Dragon Roll, Tonkotsu Ramen |
| El Mariachi Cantina | Mexican | Chicken Mole, Fish Tacos, Carnitas Burrito |
| Taj Mahal Palace | Indian | Butter Chicken, Garlic Naan, Samosas |
| Le Petit Bistro | French | Coq au Vin, Duck Confit, Crème Brûlée |
| Bangkok Spice Kitchen | Thai | Pad Thai, Green Curry, Massaman Curry |
| Smokey's BBQ Pit | American BBQ | Smoked Brisket, BBQ Ribs, Pulled Pork |
| Olive Grove Mediterranean | Mediterranean | Mezze Platter, Lamb Kebab, Grilled Octopus |
| Dragon Palace Chinese | Chinese | Peking Duck, Xiao Long Bao, Kung Pao Chicken |
| Seoul Kitchen | Korean | Galbi, Bibimbap, Korean Fried Chicken |

## 🔍 Validation Rules

### Restaurant

- **Name:** Required, max 200 characters
- **Cuisine:** Required, max 100 characters
- **Address:** Required, max 500 characters
- **Website:** Optional, must be valid URL if provided
- **RecommendedDishes:** Optional, array of strings (each max 100 characters)
- **FeedbackText:** Optional, max 2000 characters

## 🐛 Troubleshooting

### Cosmos DB Connection Issues

**Problem:** API fails to start with connection errors

**Solution:**
1. Verify Cosmos DB Emulator is running
2. Check that the endpoint is `https://localhost:8081`
3. Ensure the emulator certificate is trusted
4. Try restarting the emulator

### SSL Certificate Errors

**Problem:** "The SSL connection could not be established"

**Solution:**
```powershell
# PowerShell - Add -SkipCertificateCheck to your Invoke-RestMethod calls
# OR install the Cosmos DB Emulator certificate to your trusted root
```

### Database Not Created

**Problem:** Containers don't exist

**Solution:**
- The API automatically creates the database and containers on startup
- Check the console logs for initialization messages
- Verify you have sufficient permissions in the emulator
- If you have old data, run the database reset utility:
  ```powershell
  dotnet run --project FoodieApp.DbReset
  ```

### Port Already in Use

**Problem:** "Address already in use"

**Solution:**
```powershell
# Change the port in launchSettings.json or use:
dotnet run --urls "https://localhost:5002"
```

## 📚 Project Structure

```
FoodieAppDemo/
├── FoodieApp.Domain/
│   └── Entities/                 # Domain models (Restaurant)
├── FoodieApp.Application/
│   ├── DTOs/                     # Data Transfer Objects
│   ├── Interfaces/               # Repository contracts
│   └── Validators/               # FluentValidation rules
├── FoodieApp.Infrastructure/
│   ├── Configuration/            # Settings classes
│   ├── Data/                     # Data seeder
│   ├── Repositories/             # Cosmos DB implementations
│   └── ServiceCollectionExtensions.cs
├── FoodieApp.Api/
│   ├── Controllers/              # REST endpoints
│   ├── Middleware/               # Exception handling
│   └── Program.cs               # Application startup
├── FoodieApp.BlazorUI/
│   ├── Pages/                    # Razor components
│   │   ├── Home.razor
│   │   ├── Restaurants.razor
│   │   ├── RestaurantDetails.razor
│   │   ├── CreateRestaurant.razor
│   │   └── EditRestaurant.razor
│   ├── Services/                 # HTTP service layer
│   └── Program.cs
├── FoodieApp.Tests/
│   ├── Unit/                    # Unit tests
│   └── Integration/             # Integration tests
├── FoodieApp.DbReset/            # Database reset utility
└── Scripts/                      # Utility scripts
	├── Reset-Database.bat
	├── Reset-CosmosDb.ps1
	├── DATABASE-RESET-GUIDE.md
	└── QUICK-RESET.md
```

## 🎯 Key Features

✅ **Clean Architecture** - Separation of concerns with layered design  
✅ **Blazor WebAssembly UI** - Modern, interactive client-side web application  
✅ **Cosmos DB Integration** - Optimized partition key strategy  
✅ **Multi-tenant Ready** - TenantId support for future scalability  
✅ **Restaurant Discovery** - Browse restaurants with recommended dishes  
✅ **Customer Feedback** - View aggregated feedback for each restaurant  
✅ **Validation** - Comprehensive FluentValidation rules  
✅ **Error Handling** - Global exception middleware with proper HTTP codes  
✅ **Logging** - Structured logging with correlation IDs  
✅ **API Documentation** - Auto-generated Swagger/OpenAPI  
✅ **Testing** - Unit and integration test coverage  
✅ **Async/Await** - Fully asynchronous API  
✅ **Database Reset Utility** - Easy data migration and cleanup tools

## 🔄 Recent Changes (v2.0)

### Removed Features
- ❌ Reviews entity and Reviews container
- ❌ Reviewer management
- ❌ Reviews API endpoints
- ❌ Reviews UI pages

### Added Features
- ✅ **RecommendedDishes** property on Restaurant (list of signature dishes)
- ✅ **FeedbackText** property on Restaurant (customer feedback summary)
- ✅ **FoodieApp.BlazorUI** - Complete Blazor WebAssembly frontend
- ✅ **FoodieApp.DbReset** - Database reset utility
- ✅ Comprehensive database reset scripts and guides
- ✅ Enhanced sample data with 10 diverse restaurants

### Migration Path
If upgrading from v1.x with existing data:
1. Run: `dotnet run --project FoodieApp.DbReset`
2. Restart API (F5) to recreate database with new schema
3. Sample data will automatically include new properties

## 📝 License

This is a sample project for demonstration purposes.

## 🤝 Contributing

This is a sample project. Feel free to fork and modify for your own use.

## 📧 Support

For issues or questions, please review the troubleshooting section or check the Cosmos DB emulator documentation.
