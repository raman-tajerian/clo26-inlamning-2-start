using MongoDB.Driver;
using Recept.Models;

namespace Recept.Data;

/// <summary>
/// Sparar och hämtar kategorier i MongoDB och flyttar recept vid borttagning.
/// </summary>
public class MongoCategoryRepository : Recept.Services.ICategoryRepository
{
    private readonly IMongoCollection<Category> _categories;
    private readonly IMongoCollection<Recipe> _recipes;

    public MongoCategoryRepository(IMongoCollection<Category> categories, IMongoCollection<Recipe> recipes)
    {
        _categories = categories;
        _recipes = recipes;
        SeedIfEmpty();
    }

    public List<Category> GetAll() =>
        _categories.Find(FilterDefinition<Category>.Empty).SortBy(c => c.Id).ToList();

    public Category? GetById(int id) =>
        _categories.Find(c => c.Id == id).FirstOrDefault();

    public Category? GetDefaultOther()
    {
        string target = Category.DefaultOtherName.Trim();
        return _categories.Find(FilterDefinition<Category>.Empty)
            .ToList()
            .FirstOrDefault(c => string.Equals(c.Name?.Trim(), target, StringComparison.OrdinalIgnoreCase));
    }

    public void Add(Category category)
    {
        // Räknar fram nästa id eftersom modellen använder int
        Category? last = _categories.Find(FilterDefinition<Category>.Empty)
            .SortByDescending(c => c.Id)
            .FirstOrDefault();
        category.Id = (last?.Id ?? 0) + 1;
        _categories.InsertOne(category);
    }

    public void Update(Category category)
    {
        _categories.ReplaceOne(c => c.Id == category.Id, category);
    }
    public void Delete(int id)
    {
        _categories.DeleteOne(c => c.Id == id);
    }

    public void ReassignRecipesCategory(int fromCategoryId, int toCategoryId)
    {
        // Flyttar recept till målkategorin innan den gamla kategorin raderas
        FilterDefinition<Recipe> filter = Builders<Recipe>.Filter.Eq(r => r.CategoryId, fromCategoryId);
        UpdateDefinition<Recipe> update = Builders<Recipe>.Update.Set(r => r.CategoryId, toCategoryId);
        _recipes.UpdateMany(filter, update);
    }

    private void SeedIfEmpty()
    {
        if (_categories.CountDocuments(FilterDefinition<Category>.Empty) > 0)
        {
            return;
        }

        string[] defaultNames = ["Frukost", "Lunch", "Middag", "Efterrätt", "Bakning", Category.DefaultOtherName];
        foreach (string name in defaultNames)
        {
            Add(new Category { Name = name });
        }
    }
}