using Recept.Models;

namespace Recept.Services;

/// <summary>
/// Hanterar kategorier, veckogränser och flytt av recept till "Övrigt" i databasen.
/// </summary>
public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _categories;

    public CategoryService(ICategoryRepository categories)
    {
        _categories = categories ?? throw new ArgumentNullException(nameof(categories));
    }

    public List<Category> GetAll() => _categories.GetAll();

    public void Add(string name)
    {
        string trimmed = (name ?? "").Trim();
        if (string.IsNullOrWhiteSpace(trimmed))
        {
            throw new ArgumentException("Kategorinamnet får inte vara tomt.");
        }

        bool exists = _categories.GetAll()
            .Any(c => string.Equals(c.Name.Trim(), trimmed, StringComparison.OrdinalIgnoreCase));
        if (exists)
        {
            throw new ArgumentException($"Kategorin \"{trimmed}\" finns redan.");
        }

        _categories.Add(new Category { Name = trimmed });
    }

    public void Delete(int categoryId)
    {
        Category category = _categories.GetById(categoryId)
            ?? throw new ArgumentException("Kategorin hittades inte.");

        if (!category.CanBeDeleted())
        {
            throw new ArgumentException($"Kategorin \"{Category.DefaultOtherName}\" kan inte tas bort.");
        }

        Category other = _categories.GetDefaultOther()
            ?? throw new InvalidOperationException($"Standardkategorin \"{Category.DefaultOtherName}\" saknas i databasen.");

        _categories.ReassignRecipesCategory(category.Id, other.Id);
        _categories.Delete(category.Id);
    }

    public void SetWeeklyLimit(int categoryId, int maxPerWeek)
    {
        if (maxPerWeek <= 0)
        {
            throw new ArgumentException("Veckogränsen måste vara minst 1.");
        }

        Category category = _categories.GetById(categoryId)
            ?? throw new ArgumentException("Kategorin hittades inte.");

        category.WeeklyLimit = maxPerWeek;
        _categories.Update(category);
    }
}