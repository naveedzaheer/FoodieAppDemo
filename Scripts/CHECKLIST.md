# ✅ Database Reset Checklist

## Quick Start (Choose One)

### Option A: Fastest (30 seconds)
```powershell
cd C:\NZ\Samples\FoodieAppDemo
dotnet run --project FoodieApp.DbReset
```
✅ When prompted, type `y` to confirm  
✅ Press `F5` in Visual Studio  
✅ Done!

---

### Option B: Guided
```powershell
.\Scripts\Reset-CosmosDb-Simple.ps1
```
✅ Follow the on-screen instructions  
✅ Opens Data Explorer for manual deletion  
✅ Press `F5` in Visual Studio  
✅ Done!

---

### Option C: Batch File (Windows)
Double-click: `Scripts\Reset-Database.bat`  
✅ Press any key when prompted  
✅ Press `F5` in Visual Studio  
✅ Done!

---

## Verification Checklist

After reset and restart:

### ✅ Database Structure
- [ ] Open Cosmos DB Data Explorer: https://localhost:8081/_explorer/index.html
- [ ] Verify `FoodieAppDb` database exists
- [ ] Verify `Restaurants` container exists
- [ ] Verify **NO** `Reviews` container exists

### ✅ Sample Data
- [ ] Navigate to `Restaurants` container in Data Explorer
- [ ] Open any restaurant document
- [ ] Confirm `recommendedDishes` array exists
- [ ] Confirm `feedbackText` string exists
- [ ] Count 10 total restaurant documents

### ✅ API Endpoints
- [ ] Open Swagger UI: https://localhost:7038
- [ ] Verify `/api/restaurants` endpoints are present
- [ ] Verify **NO** `/api/reviews` endpoints exist
- [ ] Test GET `/api/restaurants` - should return 10 restaurants
- [ ] Inspect response - verify new properties are included

### ✅ Blazor UI
- [ ] Navigate to UI (check console for URL)
- [ ] Click "Restaurants" in navigation
- [ ] Verify restaurant cards display recommended dishes
- [ ] Click "View Details" on any restaurant
- [ ] Verify recommended dishes list displays
- [ ] Verify feedback text displays
- [ ] Verify **NO** reviews section exists
- [ ] Test "Edit" button - verify dishes and feedback are editable
- [ ] Test "Create Restaurant" - verify dishes and feedback inputs work

### ✅ Build Status
- [ ] Solution builds without errors: `dotnet build`
- [ ] Tests pass: `dotnet test`
- [ ] No compiler warnings about missing Review types

---

## Common Issues

### ❌ "Database already exists" when running API
**Status:** Not an error - this is expected behavior  
**Action:** The app detects and uses existing database  
**Fix:** If you want fresh data, run the reset utility first

### ❌ Old Reviews container still visible
**Status:** Database wasn't reset  
**Action:** Run the database reset utility  
**Fix:** `dotnet run --project FoodieApp.DbReset`

### ❌ Restaurants missing new properties
**Status:** Using old seeded data  
**Action:** Database needs reset  
**Fix:** Run reset utility, then restart API

### ❌ Build errors mentioning "Review" or "IReviewRepository"
**Status:** Clean build needed  
**Action:** Clean and rebuild solution  
**Fix:** 
```powershell
dotnet clean
dotnet build
```

### ❌ Blazor UI showing errors
**Status:** API not running or wrong port  
**Action:** Verify API is running on https://localhost:7038  
**Fix:** Check `FoodieApp.BlazorUI/wwwroot/appsettings.json` for correct API URL

---

## Expected Results

### Database Summary
| Item | Status |
|------|--------|
| FoodieAppDb database | ✅ Exists |
| Restaurants container | ✅ Exists |
| Reviews container | ❌ Does NOT exist |
| Sample restaurants | ✅ 10 documents |

### Restaurant Document Schema
```json
{
  "id": "string",
  "tenantId": "default-tenant",
  "name": "string",
  "cuisine": "string",
  "address": "string",
  "website": "string",
  "recommendedDishes": ["string", "string", ...],  ← NEW
  "feedbackText": "string",                         ← NEW
  "createdUtc": "datetime",
  "updatedUtc": "datetime"
}
```

### API Response Example
```json
{
  "id": "abc123",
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

---

## Support Resources

- **[Quick Reset Guide](./QUICK-RESET.md)** - Fast commands
- **[Database Reset Guide](./DATABASE-RESET-GUIDE.md)** - Detailed instructions
- **[Migration Summary](./DATABASE-MIGRATION-SUMMARY.md)** - Technical details
- **[Main README](../README.md)** - Project documentation

---

## Final Checklist Before You're Done

- [ ] Database reset successfully
- [ ] API runs without errors
- [ ] Blazor UI runs without errors
- [ ] Can view restaurant list
- [ ] Can see recommended dishes on UI
- [ ] Can see feedback text on details page
- [ ] No review-related UI elements visible
- [ ] API Swagger shows only restaurant endpoints
- [ ] Sample data includes 10 restaurants
- [ ] All restaurants have recommendedDishes array
- [ ] All restaurants have feedbackText string

---

**All Done? Great! 🎉**

You're now running FoodieApp v2.0 with:
- ✅ Restaurant discovery
- ✅ Recommended dishes
- ✅ Customer feedback
- ❌ No review subsystem

Enjoy exploring your restaurants! 🍕🍣🌮
