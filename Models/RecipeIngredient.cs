using System.ComponentModel.DataAnnotations;

namespace RecipeManager.Models;

public class RecipeIngredient
{
    public int RecipeId { get; set; }
    public Recipe Recipe { get; set; } = null!;

    public int IngredientId { get; set; }
    public Ingredient Ingredient { get; set; } = null!;

    [Required]
    [Range(0.01, 10000, ErrorMessage = "La quantité doit être supérieure à 0")]
    [Display(Name = "Quantité")]
    public double Quantity { get; set; }
}
