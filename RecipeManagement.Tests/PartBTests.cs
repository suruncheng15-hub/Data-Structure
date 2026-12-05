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
}
