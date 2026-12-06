using Recept.Models;

namespace Recept.Services;

/// <summary>
/// Bygger ett Recipe steg för steg (Builder-mönstret). Ett recept har många delar
/// och flera är valfria, så en builder är tydligare än en lång konstruktor.
/// </summary>
public class RecipeBuilder
{
    private readonly Recipe _recipe = new();

    public RecipeBuilder WithName(string name)
    {
        _recipe.Name = name.Trim();
        return this;
    }

    public RecipeBuilder WithServings(int servings)
    {
        _recipe.Servings = servings;
        return this;
    }

    public RecipeBuilder WithCategory(int categoryId)
    {
        _recipe.CategoryId = categoryId;
        return this;
    }

    public RecipeBuilder WithChef(int chefId)
    {
        _recipe.ChefId = chefId;
        return this;
    }

    public RecipeBuilder WithNote(string? note)
    {
        _recipe.Note = string.IsNullOrWhiteSpace(note) ? null : note.Trim();
        return this;
    }

    public RecipeBuilder WithIngredient(string name, decimal amount, string unit)
    {
        _recipe.Ingredients.Add(new Ingredient
        {
            Name = name.Trim(),
            Amount = amount,
            Unit = unit.Trim()
        });
        return this;
    }

    public Recipe Build() => _recipe;
}