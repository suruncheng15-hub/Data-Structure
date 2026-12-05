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
}
