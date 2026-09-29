# 🔧 Quick Reset Cosmos DB

## Fastest Method (30 seconds)

```powershell
# Run this utility
dotnet run --project FoodieApp.DbReset
```

Then press `F5` to start the API - Done! ✅

---

## Alternative: Manual (1 minute)

1. Open: https://localhost:8081/_explorer/index.html
2. Delete `FoodieAppDb` database
3. Press `F5` in Visual Studio

---

## What This Does

✅ Removes old `Reviews` container  
✅ Recreates `Restaurants` container  
✅ Adds 10 sample restaurants  
✅ Each restaurant has:
   - `recommendedDishes` (array of strings)
   - `feedbackText` (string)

---

## Verify It Worked

**API:** GET https://localhost:7038/api/restaurants

```json
{
  "name": "Bella Italia Trattoria",
  "recommendedDishes": ["Margherita Pizza", "Fettuccine Alfredo"],
  "feedbackText": "Authentic Italian cuisine..."
}
```

**UI:** Browse to Restaurants page - should show recommended dishes

---

See [DATABASE-RESET-GUIDE.md](./DATABASE-RESET-GUIDE.md) for detailed instructions.
