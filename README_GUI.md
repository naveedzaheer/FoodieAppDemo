# FoodieApp - Getting Started Guide

## 🎉 Your Beautiful GUI is Ready!

I've created a complete Blazor WebAssembly GUI for your FoodieApp with the following features:

### ✨ Features

- **🏠 Home Page**: Welcoming landing page with navigation to restaurants and reviews
- **🏢 Restaurant Management**: 
  - View all restaurants in beautiful cards
  - Create new restaurants
  - Edit existing restaurants  
  - Delete restaurants (with confirmation)
  - View restaurant details with all reviews
- **⭐ Review System**:
  - View all reviews across all restaurants
  - Write new reviews with star ratings
  - Add recommended dishes
  - Edit and delete reviews

### 🎨 UI Highlights

- Modern gradient card design
- Beautiful hover effects
- Responsive Bootstrap 5 layout
- Bootstrap Icons for visual appeal
- Star rating system
- Loading states and smooth animations
- Empty states for better UX

## 🚀 How to Run

### Prerequisites
Make sure Cosmos DB Emulator is running (already configured in your project)

### Step 1: Start the API
```powershell
cd C:\NZ\Samples\FoodieAppDemo\FoodieApp.Api
dotnet run
```

The API will start at: `https://localhost:7038`

### Step 2: Start the Blazor UI (in a new terminal)
```powershell
cd C:\NZ\Samples\FoodieAppDemo\FoodieApp.BlazorUI
dotnet run
```

The Blazor app will open automatically in your browser!

### Alternative: Run Both from Visual Studio
1. Right-click on the solution
2. Select "Configure Startup Projects..."
3. Choose "Multiple startup projects"
4. Set both `FoodieApp.Api` and `FoodieApp.BlazorUI` to "Start"
5. Click OK and press F5

## 📁 Project Structure

```
FoodieApp.BlazorUI/
├── Models/              # DTOs matching your API
│   ├── RestaurantDto.cs
│   └── ReviewDto.cs
├── Services/            # HTTP client services
│   ├── IRestaurantService.cs
│   ├── RestaurantService.cs
│   ├── IReviewService.cs
│   └── ReviewService.cs
├── Pages/              # Razor pages
│   ├── Home.razor
│   ├── Restaurants.razor           # List all restaurants
│   ├── CreateRestaurant.razor      # Add new restaurant
│   ├── EditRestaurant.razor        # Edit restaurant
│   ├── RestaurantDetails.razor     # View details + reviews
│   ├── Reviews.razor               # List all reviews
│   └── CreateReview.razor          # Write a review
├── Layout/
│   └── MainLayout.razor # Navigation and footer
└── wwwroot/
	├── css/app.css      # Beautiful custom styles
	└── appsettings.json # API endpoint configuration
```

## 🎯 Usage Examples

### Creating a Restaurant
1. Click "Restaurants" in the navigation
2. Click "+ Add Restaurant" button
3. Fill in the form:
   - Restaurant Name
   - Cuisine Type (e.g., Italian, Chinese)
   - Address
   - Website (optional)
4. Click "Create Restaurant"

### Writing a Review
1. Navigate to a restaurant's detail page
2. Click "+ Add Review" button
3. Fill in your details:
   - Select rating (1-5 stars)
   - Your name
   - Email
   - Review text
   - Recommended dishes (comma-separated)
4. Click "Submit Review"

### Editing & Deleting
- Use the action buttons on each restaurant/review card
- Delete actions require confirmation
- All changes sync with your Cosmos DB

## 🎨 Customization

### Changing the API URL
Edit `FoodieApp.BlazorUI/wwwroot/appsettings.json`:
```json
{
  "ApiBaseUrl": "https://your-api-url"
}
```

### Styling
All custom CSS is in `wwwroot/css/app.css`. Colors, gradients, and animations can be easily modified.

### Bootstrap Icons
The app uses Bootstrap Icons CDN. Available icons: https://icons.getbootstrap.com/

## 🔧 Technologies Used

- **Frontend**: Blazor WebAssembly (.NET 10)
- **UI Framework**: Bootstrap 5.3
- **Icons**: Bootstrap Icons 1.11
- **HTTP Communication**: System.Net.Http.Json
- **API**: ASP.NET Core Web API
- **Database**: Azure Cosmos DB

## ✅ What's Already Configured

- ✅ CORS enabled in your API
- ✅ Dependency injection for services
- ✅ Proper error handling
- ✅ Responsive design
- ✅ Loading states
- ✅ Form validation
- ✅ Confirmation dialogs

## 🎊 Enjoy Your New GUI!

Your FoodieApp now has a professional, modern, and user-friendly interface. All CRUD operations for restaurants and reviews are fully functional!

Happy coding! 🚀
