# Cosmos DB Database Reset Guide

This guide explains how to reset your Cosmos DB Emulator database to remove the old Reviews container and update sample data with the new Restaurant properties (RecommendedDishes and FeedbackText).

## Why Reset?

After the recent changes:
- ✅ **Removed**: `Review` entity and `Reviews` container
- ✅ **Added**: `RecommendedDishes` property to Restaurant (list of strings)
- ✅ **Added**: `FeedbackText` property to Restaurant (string)

Old data in Cosmos DB may still have:
- The Reviews container (no longer used)
- Restaurant documents without the new properties

## Reset Options

### Option 1: Use Cosmos DB Data Explorer (Easiest ✨)

1. **Open Cosmos DB Emulator Data Explorer**
   ```
   https://localhost:8081/_explorer/index.html
   ```

2. **Delete the database**
   - Find `FoodieAppDb` in the left panel
   - Click the `...` menu next to the database name
   - Select **Delete Database**
   - Confirm by typing the database name: `FoodieAppDb`

3. **Restart the API**
   - Press `F5` in Visual Studio to start `FoodieApp.Api`
   - Database will be automatically recreated with:
	 - ✅ **Only** Restaurants container (no Reviews)
	 - ✅ 10 sample restaurants with RecommendedDishes and FeedbackText

---

### Option 2: Run the C# Reset Utility (Programmatic 🔧)

1. **Run the utility project**
   ```powershell
   dotnet run --project FoodieApp.DbReset
   ```

2. **Confirm deletion** when prompted

3. **Restart the API** (F5 in Visual Studio)

---

### Option 3: Run PowerShell Script (Automated 🚀)

**Simple Interactive Script:**
```powershell
.\Scripts\Reset-CosmosDb-Simple.ps1
```
This script guides you through the manual process.

**Advanced REST API Script:**
```powershell
.\Scripts\Reset-CosmosDb.ps1
```
This script uses REST API to delete the database programmatically.

---

### Option 4: Nuclear Option (Full Emulator Reset ☢️)

Use this only if other methods fail:

1. **Stop Cosmos DB Emulator**
   - Right-click the emulator icon in system tray
   - Select **Exit**

2. **Delete emulator data**
   ```powershell
   Remove-Item "$env:LOCALAPPDATA\CosmosDBEmulator" -Recurse -Force
   ```

3. **Restart Cosmos DB Emulator**
   - Launch from Start Menu: `Azure Cosmos DB Emulator`

4. **Start the API** (F5 in Visual Studio)

---

## Verification

After resetting and restarting the API, verify the changes:

### 1. Check Containers

Navigate to Data Explorer: `https://localhost:8081/_explorer/index.html`

You should see:
- ✅ `FoodieAppDb` database
- ✅ `Restaurants` container
- ❌ No `Reviews` container

### 2. Check Sample Data

Open any restaurant document. It should have:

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
  "createdUtc": "2024-...",
  "updatedUtc": "2024-..."
}
```

### 3. Test the API

**Get all restaurants:**
```http
GET https://localhost:7038/api/restaurants
```

**Response should include** the new properties:
```json
[
  {
	"id": "...",
	"name": "Bella Italia Trattoria",
	"cuisine": "Italian",
	"recommendedDishes": ["Margherita Pizza", "Fettuccine Alfredo", "Tiramisu"],
	"feedbackText": "Authentic Italian cuisine in the heart of Seattle...",
	...
  }
]
```

### 4. Test the Blazor UI

1. Start both `FoodieApp.Api` and `FoodieApp.BlazorUI`
2. Navigate to `https://localhost:7xxx/restaurants`
3. Verify:
   - ✅ Restaurant cards show recommended dishes
   - ✅ Restaurant details page shows feedback text
   - ❌ No reviews navigation or pages

---

## Sample Data Included

After reset, you'll have 10 restaurants with diverse cuisines:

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

Each restaurant includes:
- ✅ 3-4 recommended signature dishes
- ✅ Customer feedback highlighting restaurant strengths

---

## Troubleshooting

### Issue: Database won't delete

**Solution:** Stop Visual Studio debugger, close all connections, then try again.

### Issue: Emulator not responding

**Solution:** Restart Cosmos DB Emulator from system tray.

### Issue: "Database already exists" error

**Solution:** This is normal. The app detects existing database and uses it. To force reset, delete it first.

### Issue: Sample data not seeding

**Solution:** 
- Ensure you're running in **Development** environment
- Check `launchSettings.json` has `"ASPNETCORE_ENVIRONMENT": "Development"`
- Restart the API

---

## Additional Resources

- [Cosmos DB Emulator Documentation](https://learn.microsoft.com/azure/cosmos-db/emulator)
- [Azure Cosmos DB .NET SDK](https://learn.microsoft.com/azure/cosmos-db/nosql/sdk-dotnet-v3)
- [FoodieApp Architecture](../README.md)

---

**Last Updated:** January 2026  
**FoodieApp Version:** 2.0 (Post-Reviews Removal)
