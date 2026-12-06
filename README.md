# C# Practice

A learning archive for my C# study: short exercises, programming fundamentals, and pharmacy-themed console practice.

I am currently learning C#. My earlier C++ and object-oriented programming work gives me a foundation, while this repository records concepts I practice as I progress.

## Repository layout

```text
.gitignore
FirstProject.slnx
FirstProject.csproj
Program.cs
Exercises/
├── Arrays/
├── Assessments/
├── Basics/
├── Conditionals/
└── Loops/
Experiments/
├── 01-Basics/
├── 02-InputAndExceptions/
├── 03-Operators/
├── 04-Pharmacy/
└── Archive/
```

- **Exercises** contains named practice problems and small console exercises.
- **Experiments** contains short topic snippets and earlier commented practice notes.
- `Program.cs` is the console entry point. It currently selects the exercise being worked on.

## Open and run

Open `FirstProject.slnx` in Visual Studio with the .NET SDK installed. The project targets .NET 10. To try a different exercise, select its `Run()` method from `Program.cs` when that exercise has an entry method.

Some exercises are still in progress, and not every method is connected to the entry point yet. This repository is a study log, not a finished application.

## Topics practiced

- Variables, types, conversions, and arithmetic
- Conditions, switch statements, loops, and arrays
- Console input and basic validation
- Small pharmacy-themed examples and assessment exercises

## Keeping the archive tidy

Generated Visual Studio folders such as `.vs/`, `bin/`, and `obj/` are excluded with `.gitignore`. New exercises are grouped by the topic being studied; completed projects can be documented separately when they grow beyond practice examples.
