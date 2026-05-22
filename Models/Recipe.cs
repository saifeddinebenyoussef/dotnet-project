using System.ComponentModel.DataAnnotations;

namespace RecipeManager.Models;

public class Recipe
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Le nom est obligatoire")]
    [StringLength(150)]
    [Display(Name = "Nom de la recette")]
    public string Name { get; set; } = string.Empty;

    [StringLength(1000)]
    [Display(Name = "Description")]
    public string? Description { get; set; }

    [Required]
    [Range(1, 100, ErrorMessage = "Le nombre de personnes doit être entre 1 et 100")]
    [Display(Name = "Nombre de personnes")]
    public int Servings { get; set; } = 1;

    [Required]
    [Display(Name = "Catégorie")]
    public MealCategory Category { get; set; }

    [Required]
    [Display(Name = "Type de cuisine")]
    public CuisineType CuisineType { get; set; }

    public ICollection<RecipeIngredient> RecipeIngredients { get; set; } = new List<RecipeIngredient>();

    public double TotalCalories => RecipeIngredients.Sum(ri => ri.Ingredient?.CaloriesPerUnit * ri.Quantity ?? 0);

    public double CaloriesPerPerson => Servings > 0 ? TotalCalories / Servings : 0;
}
