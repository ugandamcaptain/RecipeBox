using System.ComponentModel.DataAnnotations;

namespace RecipeBox.Models;

public class Ingredient
{
    [Key]
    public int Id { get; set; }

    [Required(ErrorMessage = "Numele ingredientului este obligatoriu")]
    public string Name { get; set; } = string.Empty;

    // cheia externă către rețeta din care face parte ingredientul
    public int RecipeId { get; set; }

    public virtual Recipe Recipe { get; set; } = null!;
}