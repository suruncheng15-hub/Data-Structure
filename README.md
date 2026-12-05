# Recipe Management System — Part B

This console application searches a recipe catalogue by title or ingredient, reports the recipes with the most protein, and tracks saved recipes during the current session. It also supports the Part A shopping list, cooking plan and step-by-step cooking workflows.

## Build, run and test

Install the .NET 10 SDK. Run these commands from the directory containing `RecipeManagement.sln`.

```sh
dotnet build
dotnet run --project RecipeManagement.Application -- data/recipes.json
dotnet test
```

Menu options 15 and 16 search by title and ingredient. Option 17 shows the highest-protein recipes. Options 18–21 save a recipe, remove a saved recipe, list saved IDs and check whether an ID is saved. To try the workflow, search for `mongolian beef`, save an ID from the results, check that it is saved and then remove it.

## Project structure

- `RecipeManagement.Application` provides the console menu.
- `RecipeManagement.Core` contains the catalogue, loader, models and public interface.
- `RecipeManagement.Tests` contains the original and new xUnit tests. The Part B tests construct small catalogues and exercise the public interface.
- `data/recipes.json` supplies the data used by the console application.
- `Design.md` explains the collection choice, integration and time complexity.
