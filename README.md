# C# Practice

A structured learning archive for my C# journey toward becoming a .NET Backend Developer. This repository contains topic-based exercises, assessments, experiments, and practical console projects.

I am currently learning C# fundamentals. The examples are intentionally kept close to the concepts I have studied so far, with pharmacy-related scenarios used to practice real-world problem solving.

## Repository structure

```text
CSharp-Practice/
├── Exercises/
│   ├── Arrays/
│   ├── Assessments/
│   ├── Basics/
│   ├── Conditionals/
│   ├── Loops/
│   └── Methods/
├── Experiments/
│   ├── 01-Basics/
│   ├── 02-InputAndExceptions/
│   ├── 03-Operators/
│   ├── 04-Pharmacy/
│   └── Archive/
├── Projects/
│   └── PharmacyInventoryManagement/
├── FirstProject.csproj
├── FirstProject.slnx
├── Program.cs
└── README.md
```

## Featured project: Pharmacy Inventory Management System

A menu-driven console application for practicing product registration, input validation, arrays, loops, searching, calculations, and inventory updates.

Current features:
- Register product names, prices, and stock quantities.
- Validate user input and reject invalid values.
- Display all products and display them in reverse order.
- Search for products by name.
- Calculate total inventory value and total stock quantity.
- Find the highest-priced and lowest-priced products.
- Identify products with low stock.
- Update a product's stock quantity.
- Handle repeated searches and stock updates.

The project is built with beginner-level C# concepts such as arrays, `for` and `while` loops, `if` statements, `switch`, `TryParse`, and basic string comparison. It is a learning project, not a production inventory system.

See [the project README](Projects/PharmacyInventoryManagement/README.md) for its details.

## Topics practiced

- Variables, data types, and conversions
- Arithmetic and operators
- Conditional statements and switch
- Loops
- Methods: declarations, parameters, return values, overloading, named and optional arguments, and parameter modifiers (`ref`, `out`, `in`, `params`)
- Arrays and basic searching
- Console input and validation
- Practical pharmacy-themed problem solving

## Run the project

1. Install the .NET SDK and open `FirstProject.slnx` in Visual Studio.
2. Choose the exercise or project entry point in `Program.cs`.
3. Build and run the project.

Generated folders such as `.vs/`, `bin/`, and `obj/` are excluded through `.gitignore`.

## Learning approach

This repository is an evolving record of my learning. Exercises are grouped by topic, while larger practical projects are kept under `Projects/`. New concepts and improvements will be added as I progress through C# and .NET.
