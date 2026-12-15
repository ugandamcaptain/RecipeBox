using System.ComponentModel.DataAnnotations;

namespace RecipeBox.Models;

public class Ingredient
{
    [Key]
    public int Id { get; set; }

    [Required(ErrorMessage = "Numele ingredientului este obligatoriu")]
    public string Name { get; set; } = string.Empty;
    public int RecipeId { get; set; }
    public virtual Recipe Recipe { get; set; } = null!;
}