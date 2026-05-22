using System.ComponentModel.DataAnnotations;

namespace RecipeManager.Models;

public class Ingredient
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Le nom est obligatoire")]
    [StringLength(100)]
    [Display(Name = "Nom")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Les calories sont obligatoires")]
    [Range(0, 10000, ErrorMessage = "Les calories doivent être entre 0 et 10000")]
    [Display(Name = "Calories par unité (kcal)")]
    public double CaloriesPerUnit { get; set; }

    [Required(ErrorMessage = "L'unité est obligatoire")]
    [StringLength(20)]
    [Display(Name = "Unité")]
    public string Unit { get; set; } = string.Empty;

    public ICollection<RecipeIngredient> RecipeIngredients { get; set; } = new List<RecipeIngredient>();
}
