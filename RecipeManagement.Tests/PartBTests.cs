using System.Linq;
using RecipeManagement.Core;

namespace RecipeManagement.Tests;

public sealed class PartBTests
{
    [Fact]
    public void TitleSearchMatchesPartOfTheTitleWithoutCaseSensitivity()
    {
        IRecipeManager manager = new RecipeManager(new[]
        {
            new Recipe { Id = 1, Title = "Roasted Tomato Soup" },
            new Recipe { Id = 2, Title = "Tomato Pasta" },
            new Recipe { Id = 3, Title = "Lentil Stew" }
        });

        var matches = manager.SearchByTitle("MAtO");

        Assert.Equal(2, matches.Count);
        Assert.Contains(matches, recipe => recipe.Id == 1);
        Assert.Contains(matches, recipe => recipe.Id == 2);
        Assert.Empty(manager.SearchByTitle("pancake"));
    }

    [Fact]
    public void BlankTitleSearchReturnsTheCatalogue()
    {
        IRecipeManager manager = new RecipeManager(new[]
        {
            new Recipe { Id = 1, Title = "Soup" }
        });

        Assert.Equal(1, Assert.Single(manager.SearchByTitle("  ")).Id);
    }

    [Fact]
    public void IngredientSearchMatchesOriginalStringsAndReturnsEachRecipeOnce()
    {
        IRecipeManager manager = new RecipeManager(new[]
        {
            new Recipe
            {
                Id = 1,
                Title = "Soup",
                Ingredients = new() { "2 cloves Garlic", "1 tsp garlic powder" }
            },
            new Recipe
            {
                Id = 2,
                Title = "Garlic Toast",
                Ingredients = new() { "1 slice bread" }
            },
            new Recipe { Id = 3, Title = "Salad" }
        });

        Assert.Equal(1, Assert.Single(manager.SearchByIngredient("gARL")).Id);
        Assert.Equal(1, Assert.Single(manager.SearchByIngredient("cloves garlic")).Id);
        Assert.Empty(manager.SearchByIngredient("ginger"));
        Assert.Equal(3, manager.SearchByIngredient("  ").Count);
    }

    [Fact]
    public void SearchesReflectRecipesAddedToAndRemovedFromTheCatalogue()
    {
        IRecipeManager manager = new RecipeManager(Array.Empty<Recipe>());
        var recipe = new Recipe { Id = 1, Title = "Carrot Soup", Ingredients = new() { "2 carrots" } };

        Assert.Empty(manager.SearchByTitle("carrot"));
        Assert.Empty(manager.SearchByIngredient("carrot"));

        Assert.True(manager.AddRecipe(recipe));
        Assert.Equal(1, Assert.Single(manager.SearchByTitle("carrot")).Id);
        Assert.Equal(1, Assert.Single(manager.SearchByIngredient("carrot")).Id);

        Assert.True(manager.RemoveRecipe(recipe.Id));
        Assert.Empty(manager.SearchByTitle("carrot"));
        Assert.Empty(manager.SearchByIngredient("carrot"));
    }

    [Fact]
    public void ProteinReportSortsKnownValuesAndRespectsTheLimit()
    {
        IRecipeManager manager = new RecipeManager(new[]
        {
            new Recipe { Id = 1, Title = "Bread", Nutrition = new() { ProteinG = 4.5 } },
            new Recipe { Id = 2, Title = "Lentils", Nutrition = new() { ProteinG = 18 } },
            new Recipe { Id = 3, Title = "Soup" },
            new Recipe { Id = 4, Title = "Pasta", Nutrition = new() },
            new Recipe { Id = 5, Title = "Tea", Nutrition = new() { ProteinG = 0 } }
        });

        Assert.Equal(new[] { 2, 1 }, manager.GetHighestProteinRecipes(2).Select(recipe => recipe.Id));
        Assert.Equal(new[] { 2, 1, 5 }, manager.GetHighestProteinRecipes(10).Select(recipe => recipe.Id));
        Assert.Empty(manager.GetHighestProteinRecipes(0));
        Assert.Empty(manager.GetHighestProteinRecipes(-1));
    }

    [Fact]
    public void ProteinReportReturnsNoRowsWhenAllProteinValuesAreMissing()
    {
        IRecipeManager manager = new RecipeManager(new[]
        {
            new Recipe { Id = 1, Title = "Soup" },
            new Recipe { Id = 2, Title = "Bread", Nutrition = new() }
        });

        Assert.Empty(manager.GetHighestProteinRecipes(3));
    }

    [Fact]
    public void SavingRejectsUnknownAndDuplicateIds()
    {
        IRecipeManager manager = new RecipeManager(new[]
        {
            new Recipe { Id = 1, Title = "Soup" }
        });

        Assert.False(manager.IsRecipeSaved(1));
        Assert.False(manager.AddSavedRecipe(99));
        Assert.False(manager.IsRecipeSaved(99));
        Assert.True(manager.AddSavedRecipe(1));
        Assert.False(manager.AddSavedRecipe(1));
        Assert.True(manager.IsRecipeSaved(1));
    }

    [Fact]
    public void SavedRecipeIdsReflectAddsAndRemovals()
    {
        IRecipeManager manager = new RecipeManager(new[]
        {
            new Recipe { Id = 1, Title = "Soup" },
            new Recipe { Id = 2, Title = "Salad" }
        });

        Assert.Empty(manager.GetSavedRecipes());
        Assert.False(manager.RemoveSavedRecipe(1));
        Assert.True(manager.AddSavedRecipe(1));
        Assert.True(manager.AddSavedRecipe(2));
        Assert.Equal(new[] { 1, 2 }, manager.GetSavedRecipes().Order());

        Assert.True(manager.RemoveSavedRecipe(1));
        Assert.False(manager.RemoveSavedRecipe(1));
        Assert.False(manager.IsRecipeSaved(1));
        Assert.Equal(2, Assert.Single(manager.GetSavedRecipes()));
        Assert.True(manager.RemoveSavedRecipe(2));
        Assert.Empty(manager.GetSavedRecipes());
    }

    [Fact]
    public void PreviouslyListedSavedIdsSurviveLaterRemovals()
    {
        IRecipeManager manager = new RecipeManager(new[]
        {
            new Recipe { Id = 1, Title = "Soup" }
        });
        Assert.True(manager.AddSavedRecipe(1));

        var savedBeforeRemoval = manager.GetSavedRecipes();

        Assert.True(manager.RemoveSavedRecipe(1));
        Assert.Equal(1, Assert.Single(savedBeforeRemoval));
        Assert.Empty(manager.GetSavedRecipes());
    }

    [Fact]
    public void SearchResultCanBePlannedCookedAndSaved()
    {
        IRecipeManager manager = new RecipeManager(new[]
        {
            new Recipe
            {
                Id = 7,
                Title = "Lentil Soup",
                Ingredients = new() { "1 cup lentils" },
                Instructions = new() { "Rinse the lentils", "Simmer until soft" },
                Nutrition = new() { ProteinG = 18 }
            },
            new Recipe { Id = 8, Title = "Salad", Nutrition = new() { ProteinG = 3 } }
        });

        Recipe selected = Assert.Single(manager.SearchByIngredient("lentils"));
        Assert.Equal(selected.Id, Assert.Single(manager.GetHighestProteinRecipes(1)).Id);
        Assert.True(manager.AddRecipeToCookingPlan(selected.Id));
        Assert.True(manager.StartCooking(selected.Id));
        Assert.Equal("Rinse the lentils", manager.CompleteNextInstruction());
        Assert.True(manager.AddSavedRecipe(selected.Id));
        Assert.Equal(selected.Id, Assert.Single(manager.GetSavedRecipes()));
        Assert.True(manager.RemoveSavedRecipe(selected.Id));
        Assert.False(manager.IsRecipeSaved(selected.Id));
        Assert.Equal(selected.Id, Assert.Single(manager.GetCookingPlan()));
        Assert.Equal("Simmer until soft", manager.PeekNextInstruction());
    }
}
