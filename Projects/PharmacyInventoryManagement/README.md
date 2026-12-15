# Pharmacy Inventory Management System

A beginner-level C# console application built to practice programming fundamentals through a pharmacy inventory scenario.

## Features

1. Register products with their names, prices, and stock quantities.
2. Validate product count, names, prices, and stock input.
3. Display all registered products.
4. Display products in reverse order.
5. Search for a product by name (case-insensitive).
6. Calculate the total inventory value.
7. Calculate the total stock quantity.
8. Find the product or products with the highest price.
9. Find the product or products with the lowest price.
10. Display products with low stock (fewer than 5 units).
11. Update a product's stock and show the old and new quantities.
12. Exit the application.

## Concepts used

- Variables and basic data types
- Parallel arrays
- `for` and `while` loops
- `if` / `else` and `switch`
- `int.TryParse` and `decimal.TryParse`
- Boolean flags
- Basic string validation and case-insensitive comparison
- Accumulators, minimum and maximum values

The implementation intentionally stays within beginner-level C# concepts. It does not use classes for each product, collections, LINQ, databases, or a graphical interface.

## Run

Open the solution in Visual Studio, make sure the application entry point in `Program.cs` calls:

```csharp
Pharmacy_Inventory_Management_System.Run();
```

Then build and run the console application.

## Current scope and limitations

- Product data is stored in memory using parallel arrays.
- Data is lost when the application closes.
- This is a learning project and is not intended for real pharmacy operations.
- Future improvements should be introduced after studying the relevant C# concepts.

## Learning status

**Version 1 – Core inventory operations and input validation.**
