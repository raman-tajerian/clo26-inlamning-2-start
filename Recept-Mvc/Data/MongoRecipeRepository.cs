using System.Text.RegularExpressions;
using MongoDB.Bson;
using MongoDB.Driver;
using Recept.Models;
using Recept.Services;

namespace Recept.Data
{
    // Hämtar och sparar recept och kockar i MongoDB
    public class MongoRecipeRepository : IRecipeRepository
    {
        private readonly IMongoCollection<Recipe> _recipes;
        private readonly IMongoCollection<Chef> _chefs;
        private const int MaxChef = 5;

        public MongoRecipeRepository(IMongoCollection<Recipe> recipes, IMongoCollection<Chef> chefs)
        {
            _recipes = recipes;
            _chefs = chefs;
            SeedIfEmpty();
        }

        public List<Recipe> GetAllRecipes()
        {
            List<Recipe> recipes = _recipes.Find(FilterDefinition<Recipe>.Empty)
                .SortBy(r => r.Name)
                .ToList();
            AttachChefs(recipes);
            return recipes;
        }

        public Recipe? GetRecipe(int id)
        {
            Recipe? recipe = _recipes.Find(r => r.Id == id).FirstOrDefault();
            if (recipe != null)
            {
                AttachChefs(new List<Recipe> { recipe });
            }
            return recipe;
        }

        public void AddRecipe(Recipe recipe)
        {
            // Hitta högsta id och lägg till 1 för nästa recept
            Recipe? last = _recipes.Find(FilterDefinition<Recipe>.Empty)
                .SortByDescending(r => r.Id)
                .FirstOrDefault();
            recipe.Id = (last?.Id ?? 0) + 1;
            _recipes.InsertOne(recipe);
        }

        public void DeleteRecipe(int id)
        {
            _recipes.DeleteOne(r => r.Id == id);
        }

        public List<Recipe> SearchByIngredient(string ingredientName)
        {
            // "i" = ignorerar versaler/gemener, Escape = specialtecken tas bokstavligt
            BsonRegularExpression pattern = new BsonRegularExpression(Regex.Escape(ingredientName.Trim()), "i");
            FilterDefinition<Recipe> filter = Builders<Recipe>.Filter.ElemMatch(
                r => r.Ingredients,
                Builders<Ingredient>.Filter.Regex(i => i.Name, pattern));

            List<Recipe> recipes = _recipes.Find(filter).ToList();
            AttachChefs(recipes);
            return recipes;
        }

        public List<Chef> GetAllChefs()
        {
            return _chefs.Find(FilterDefinition<Chef>.Empty).SortBy(c => c.FirstName).ToList();
        }

        public void AddChef(Chef chef)
        {
            if (_chefs.CountDocuments(FilterDefinition<Chef>.Empty) >= MaxChef)
            {
                throw new ArgumentException($"Max {MaxChef} kockar");
            }
            Chef? last = _chefs.Find(FilterDefinition<Chef>.Empty)
                .SortByDescending(c => c.Id)
                .FirstOrDefault();
            chef.Id = (last?.Id ?? 0) + 1;
            _chefs.InsertOne(chef);
        }

        // Lägger till rätt kock-objekt på varje recept efter läsning
        private void AttachChefs(List<Recipe> recipes)
        {
            Dictionary<int, Chef> chefsById = GetAllChefs().ToDictionary(c => c.Id);
            foreach (Recipe recipe in recipes)
            {
                recipe.Chef = chefsById.GetValueOrDefault(recipe.ChefId);
            }
        }

        // Fyller på med lite startdata om samlingarna är tomma
        private void SeedIfEmpty()
        {
            if (_chefs.CountDocuments(FilterDefinition<Chef>.Empty) == 0)
            {
                AddChef(new Chef { FirstName = "Kim" });
            }

            if (_recipes.CountDocuments(FilterDefinition<Recipe>.Empty) == 0)
            {
                // Måste matcha id:n i CategoryService
                AddRecipe(new Recipe
                {
                    Name = "Pannkakor",
                    Servings = 4,
                    CategoryId = 1,
                    ChefId = 1,
                    Ingredients = new List<Ingredient>
                    {
                        new Ingredient { Name = "vetemjöl", Amount = 2.5m, Unit = "dl" },
                        new Ingredient { Name = "mjölk", Amount = 6m, Unit = "dl" },
                        new Ingredient { Name = "ägg", Amount = 3m, Unit = "st" }
                    }
                });
                AddRecipe(new Recipe
                {
                    Name = "Tomatsoppa",
                    Servings = 4,
                    CategoryId = 2,
                    ChefId = 1,
                    Ingredients = new List<Ingredient>
                    {
                        new Ingredient { Name = "krossade tomater", Amount = 800m, Unit = "g" },
                        new Ingredient { Name = "grönsaksbuljong", Amount = 5m, Unit = "dl" },
                        new Ingredient { Name = "gul lök", Amount = 1m, Unit = "st" }
                    }
                });
            }
        }
    }
}