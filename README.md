# Recipe Management System — Part A

Part A implements the recipe catalogue, shopping list, cooking plan, removed-recipe history and cooking instructions in `RecipeManager`. The Application menu and JSON loader are supplied.

## What is supplied

- `RecipeManagement.Core/Models/` — recipe model classes
- `RecipeManagement.Core/RecipeLoader.cs` — reads `data/recipes.json`
- `RecipeManagement.Core/IRecipeManager.cs` — public API
- `RecipeManagement.Application/` — console menu (options labelled PartA / PartB)
- `RecipeManagement.Tests/` — example tests
- `data/recipes.json` — recipe dataset

## Implementation

**Part A** — `RecipeManager.cs` uses:

- `Dictionary<int, Recipe>`
- `List<string>`
- `LinkedList<int>`
- `Stack<int>`
- `Queue<string>`

**Part B** — LINQ searches, protein report and saved-recipe methods remain as starter stubs for the next assignment.

## Build and run

Install the .NET 10 SDK and run these commands from the folder containing `RecipeManagement.sln`:

```bash
dotnet build
dotnet test
dotnet run --project RecipeManagement.Application -- data/recipes.json
```

Menu options 1–14 implement Part A. Options 15–21 belong to Part B and still print a **Not implemented** message.

## Tests and version

The 3 supplied tests are retained. `PartATests.cs` adds 26 test cases covering the five collections, invalid and missing IDs, empty states, ordering, and a combined workflow. All 29 tests passed with .NET SDK 10.0.403; the build had no warnings or errors. The console was also checked with the supplied recipe dataset.

The submitted source version is tagged `part-a-submission`. Local Git history starts on 7 November 2026. No remote repository was configured at packaging time.

## AI acknowledgement

AI acknowledgement: OpenAI Codex assisted with the Part A implementation, tests and build verification.
