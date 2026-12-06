using Recept.Models;

namespace Recept.Services;

public interface ICategoryRepository
{
    List<Category> GetAll();
    Category? GetById(int id);
    Category? GetDefaultOther();
    void Add(Category category);
    void Update(Category category);
    void Delete(int id);
    void ReassignRecipesCategory(int fromCategoryId, int toCategoryId);
}