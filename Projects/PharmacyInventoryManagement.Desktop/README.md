# Pharmacy Inventory Management — Desktop Edition

A Windows desktop evolution of the original beginner C# console project. The original console implementation remains unchanged.

## Stack
- C# / .NET 10 for Windows
- WPF + XAML
- SQLite via Microsoft.Data.Sqlite
- Local persistent storage in %LOCALAPPDATA%/PharmacyInventory/inventory.db

## Included in this first desktop milestone
- Dashboard cards for product count, total units, inventory value and low-stock count.
- Product table with live search across name, category and brand.
- Add product dialog with input validation and unique product names.
- Update stock with non-negative quantity validation and a stock-history record.
- Low-stock view (fewer than 5 units).
- Inventory summary report.
- Demo seed data on first launch only; subsequent launches load the saved SQLite database.

## Run
Open this folder's `PharmacyInventoryManagement.Desktop.csproj` in Visual Studio on Windows with the .NET 10 SDK and WPF workload, then run.

Or from a Windows terminal:
```powershell
dotnet restore Projects/PharmacyInventoryManagement.Desktop/PharmacyInventoryManagement.Desktop.csproj
dotnet run --project Projects/PharmacyInventoryManagement.Desktop/PharmacyInventoryManagement.Desktop.csproj
```

## Notes
- This is a portfolio/learning application, not validated for real pharmacy dispensing or regulated inventory operations.
- The desktop app is intentionally separate from the original console project so the learning milestone is preserved.
- Product deletion/editing and richer stock-history screens are planned follow-up enhancements.
