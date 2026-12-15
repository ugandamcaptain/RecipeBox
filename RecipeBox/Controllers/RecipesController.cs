using RecipeBox.Data;
using RecipeBox.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace RecipeBox.Controllers;

public class RecipesController : Controller
{
    private readonly ApplicationDbContext db;

    public RecipesController(ApplicationDbContext context)
    {
        db = context;
    }

    public IActionResult Index()
    {
        var recipes = from recipe in db.Recipes.Include(r => r.Category)
                      orderby recipe.Title
                      select recipe;

        ViewBag.Recipes = recipes;

        return View();
    }

    public IActionResult Show(int id)
    {
        Recipe? recipe = db.Recipes
                           .Include(r => r.Category)
                           .Include(r => r.Reviews.OrderBy(rv => rv.Date))
                           .Where(r => r.Id == id)
                           .FirstOrDefault();
        if (recipe is null)
        {
            return NotFound();
        }

        ViewBag.Recipe = recipe;

        ViewBag.Category = recipe.Category;

        var ingredients = new List<Ingredient>();

        foreach (var ingredient in db.Ingredients)
        {
            if (ingredient.RecipeId == id)
            {
                ingredients.Add(ingredient);
            }
        }

        ViewBag.Ingredients = ingredients;

        return View();
    }

    public IActionResult New()
    {
        ViewBag.Categories = db.Categories.OrderBy(c => c.CategoryName).ToList();

        return View();
    }

    [HttpPost]
    public IActionResult New(Recipe recipe)
    {
        try
        {
            db.Recipes.Add(recipe);
            db.SaveChanges();
            return RedirectToAction("Show", new { id = recipe.Id });
        }
        catch (Exception)
        {
            return RedirectToAction("New");
        }
    }

    public IActionResult Edit(int id)
    {
        Recipe? recipe = db.Recipes
                           .Include(r => r.Category)
                           .Where(r => r.Id == id)
                           .FirstOrDefault();

        if (recipe is null)
        {
            return NotFound();
        }

        ViewBag.Recipe = recipe;

        ViewBag.Category = recipe.Category;

        ViewBag.Categories = db.Categories.OrderBy(c => c.CategoryName).ToList();

        return View();
    }

    [HttpPost]
    public IActionResult Edit(int id, Recipe requestRecipe)
    {
        Recipe? recipe = db.Recipes.Find(id);

        if (recipe is null)
        {
            return NotFound();
        }

        try
        {
            recipe.Title = requestRecipe.Title;
            recipe.Description = requestRecipe.Description;
            recipe.Instructions = requestRecipe.Instructions;
            recipe.PrepTimeMinutes = requestRecipe.PrepTimeMinutes;
            recipe.Servings = requestRecipe.Servings;
            recipe.CategoryId = requestRecipe.CategoryId;

            db.SaveChanges();

            return RedirectToAction("Index");
        }
        catch (Exception)
        {
            return RedirectToAction("Edit", new { id });
        }
    }

    [HttpPost]
    public IActionResult Delete(int id)
    {
        Recipe? recipe = db.Recipes.Find(id);

        if (recipe is null)
        {
            return NotFound();
        }

        db.Recipes.Remove(recipe);
        db.SaveChanges();
        return RedirectToAction("Index");
    }
}