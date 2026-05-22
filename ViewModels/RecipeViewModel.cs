using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using RecipeManager.Models;

namespace RecipeManager.ViewModels;

public class RecipeViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Le nom est obligatoire")]
    [Display(Name = "Nom de la recette")]
    public string Name { get; set; } = string.Empty;

    [Display(Name = "Description")]
    public string? Description { get; set; }

    [Required]
    [Range(1, 100)]
    [Display(Name = "Nombre de personnes")]
    public int Servings { get; set; } = 1;

    [Required]
    [Display(Name = "Catégorie")]
    public MealCategory Category { get; set; }

    [Required]
    [Display(Name = "Type de cuisine")]
    public CuisineType CuisineType { get; set; }

    public List<SelectListItem> Ingredients { get; set; } = new();
    public List<IngredientQuantityItem> SelectedIngredients { get; set; } = new();
}

public class IngredientQuantityItem
{
    public int IngredientId { get; set; }
    public double Quantity { get; set; }
}
