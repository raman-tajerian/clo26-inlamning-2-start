using Recept.Models;

namespace Recept.Services;

/// <summary>
/// Kontraktet mellan gränssnittet och datalagret för recept och kockar. Controllers och tjänster
/// känner bara till det här gränssnittet, så MongoDB kan bytas ut utan att röra resten av appen.
/// </summary>
public interface IRecipeRepository
{
    List<Recipe> GetAllRecipes();
    Recipe? GetRecipe(int id);
    void AddRecipe(Recipe recipe);
    void DeleteRecipe(int id);
    List<Recipe> SearchByIngredient(string ingredientName);

    List<Chef> GetAllChefs();
    void AddChef(Chef chef);
}