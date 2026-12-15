using System.ComponentModel.DataAnnotations;

namespace RecipeBox.Models;

public class Recipe
{
    [Key]
    public int Id { get; set; }

    [Required(ErrorMessage = "Titlul este obligatoriu")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Descrierea rețetei este obligatorie")]
    public string Description { get; set; } = string.Empty;

    [Required(ErrorMessage = "Modul de preparare este obligatoriu")]
    public string Instructions { get; set; } = string.Empty;
    public int PrepTimeMinutes { get; set; }
    public int Servings { get; set; }

    [Required(ErrorMessage = "Categoria este obligatorie")]
    public int CategoryId { get; set; }

    public virtual Category Category { get; set; } = null!;

    public virtual ICollection<Review> Reviews { get; set; } = new List<Review>();

    public virtual ICollection<Ingredient> Ingredients { get; set; } = new List<Ingredient>();
}
