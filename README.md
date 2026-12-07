# Recipe Management System — Part B

This console application searches a recipe catalogue by title or ingredient, reports the recipes with the most protein, and tracks saved recipes during the current session. It also supports the Part A shopping list, cooking plan and step-by-step cooking workflows.

## Build, run and test

Install the .NET 10 SDK. Run these commands from the directory containing `RecipeManagement.sln`.

```sh
dotnet build
dotnet run --project RecipeManagement.Application -- data/recipes.json
dotnet test
```

## Check the Part B workflow

1. Choose option 15 and search for `mongolian beef`. Note a recipe ID from the results.
2. Choose option 16 and search for `oyster sauce`. Each matching recipe appears once.
3. Choose option 17 and enter `2`. The two displayed recipes should have protein values in descending order.
4. Choose option 18 to save the ID from step 1. Option 20 should list that ID, and option 21 should report that it is saved.
5. Choose option 19 to remove the ID. Option 21 should now report that it is unsaved.

## Project structure

- `RecipeManagement.Application` provides the console menu.
- `RecipeManagement.Core` contains the catalogue, loader, models and public interface.
- `RecipeManagement.Tests` contains the original and new xUnit tests. The Part B tests construct small catalogues and exercise the public interface.
- `data/recipes.json` supplies the data used by the console application.
- `Design.md` explains the collection choice, integration and time complexity.
