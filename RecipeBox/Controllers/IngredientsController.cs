using RecipeBox.Data;
using RecipeBox.Models;
using Microsoft.AspNetCore.Mvc;

namespace RecipeBox.Controllers;

public class IngredientsController : Controller
{
    private readonly ApplicationDbContext db;

    public IngredientsController(ApplicationDbContext context)
    {
        db = context;
    }

    [HttpPost]
    public IActionResult New(Ingredient ingredient)
    {
        try
        {
            db.Ingredients.Add(ingredient);
            db.SaveChanges();
            return RedirectToAction("Show", "Recipes", new { id = ingredient.RecipeId });
        }
        catch (Exception)
        {
            return RedirectToAction("Show", "Recipes", new { id = ingredient.RecipeId });
        }
    }

    [HttpPost]
    public IActionResult Delete(int id)
    {
        Ingredient? ingredient = db.Ingredients.Find(id);

        if (ingredient is null)
        {
            return NotFound();
        }

        int recipeId = ingredient.RecipeId;

        db.Ingredients.Remove(ingredient);
        db.SaveChanges();

        return RedirectToAction("Show", "Recipes", new { id = recipeId });
    }
}