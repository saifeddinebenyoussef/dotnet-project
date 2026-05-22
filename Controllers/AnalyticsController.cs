using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RecipeManager.Data;
using RecipeManager.Models;
using RecipeManager.ViewModels;

namespace RecipeManager.Controllers;

public class AnalyticsController : Controller
{
    private readonly AppDbContext _context;

    public AnalyticsController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var recipes = await _context.Recipes
            .Include(r => r.RecipeIngredients)
                .ThenInclude(ri => ri.Ingredient)
            .ToListAsync();

        var vm = new AnalyticsViewModel
        {
            TotalRecipes = recipes.Count,
            TotalIngredients = await _context.Ingredients.CountAsync(),

            ByCategory = Enum.GetValues<MealCategory>()
                .Select(c => new CategoryStat
                {
                    Label = RecipesController.GetCategoryLabel(c),
                    Count = recipes.Count(r => r.Category == c),
                    AvgCalories = recipes.Where(r => r.Category == c && r.RecipeIngredients.Any())
                        .Select(r => r.TotalCalories).DefaultIfEmpty(0).Average()
                }).ToList(),

            ByCuisine = Enum.GetValues<CuisineType>()
                .Select(c => new CuisineStat
                {
                    Label = RecipesController.GetCuisineLabel(c),
                    Count = recipes.Count(r => r.CuisineType == c),
                    AvgCaloriesPerPerson = recipes.Where(r => r.CuisineType == c && r.RecipeIngredients.Any())
                        .Select(r => r.CaloriesPerPerson).DefaultIfEmpty(0).Average()
                }).ToList(),

            TopCaloric = recipes
                .Where(r => r.RecipeIngredients.Any())
                .OrderByDescending(r => r.TotalCalories)
                .Take(5)
                .Select(r => new RecipeCalorieSummary
                {
                    Name = r.Name,
                    TotalCalories = r.TotalCalories,
                    CaloriesPerPerson = r.CaloriesPerPerson,
                    Servings = r.Servings,
                    CategoryLabel = RecipesController.GetCategoryLabel(r.Category),
                    CuisineLabel = RecipesController.GetCuisineLabel(r.CuisineType)
                }).ToList()
        };

        return View(vm);
    }
}
