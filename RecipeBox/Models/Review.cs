using System.ComponentModel.DataAnnotations;

namespace RecipeBox.Models;

public class Review
{
    [Key]
    public int Id { get; set; }

    [Required(ErrorMessage = "Conținutul recenziei este obligatoriu")]
    public string Content { get; set; } = string.Empty;

    public DateTime Date { get; set; }

    public int RecipeId { get; set; }

    public virtual Recipe Recipe { get; set; } = null!;
}
