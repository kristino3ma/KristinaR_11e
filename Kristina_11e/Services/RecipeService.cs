using Kristina_11e.Data;
using Kristina_11e.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kristina_11e.Services
{
    public class RecipeService
    {

        public void Add(Recipe recipe)
        {
            using var db = new RecipesDbContext();
            db.Recipes.Add(recipe);
            db.SaveChanges();
        }

        public List<Recipe> GetAll()
        {
            using var db = new RecipesDbContext();
            return db.Recipes.ToList();
        }

        public void Update(int id, string name)
        {
            using var db = new RecipesDbContext();

            var recipe = db.Recipes.FirstOrDefault(x => x.Id == id);

            if (recipe != null)
            {
                recipe.Name = name;
                db.SaveChanges();
            }
        }

        public void Delete(int id)
        {
            using var db = new RecipesDbContext();

            var recipe = db.Recipes.FirstOrDefault(x => x.Id == id);

            if (recipe != null)
            {
                db.Recipes.Remove(recipe);
                db.SaveChanges();
            }
        }
    }
}
