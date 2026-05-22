using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RecipeManager.Data;
using RecipeManager.Models;
using RecipeManager.ViewModels;

namespace RecipeManager.Controllers;

public class RecipesController : Controller
{
    private readonly AppDbContext _context;

    public RecipesController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(MealCategory? category, CuisineType? cuisine)
    {
        var query = _context.Recipes
            .Include(r => r.RecipeIngredients)
                .ThenInclude(ri => ri.Ingredient)
            .AsQueryable();

        if (category.HasValue) query = query.Where(r => r.Category == category);
        if (cuisine.HasValue) query = query.Where(r => r.CuisineType == cuisine);

        ViewBag.CategoryFilter = category;
        ViewBag.CuisineFilter = cuisine;

        return View(await query.OrderBy(r => r.Name).ToListAsync());
    }

    public async Task<IActionResult> Details(int id)
    {
        var recipe = await _context.Recipes
            .Include(r => r.RecipeIngredients)
                .ThenInclude(ri => ri.Ingredient)
            .FirstOrDefaultAsync(r => r.Id == id);

        if (recipe == null) return NotFound();
        return View(recipe);
    }

    public IActionResult Create()
    {
        LoadViewBags();
        return View(new RecipeViewModel { Ingredients = GetIngredientItems() });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(RecipeViewModel vm)
    {
        if (!ModelState.IsValid)
        {
            vm.Ingredients = GetIngredientItems();
            LoadViewBags();
            return View(vm);
        }

        var recipe = new Recipe
        {
            Name = vm.Name,
            Description = vm.Description,
            Servings = vm.Servings,
            Category = vm.Category,
            CuisineType = vm.CuisineType
        };

        foreach (var item in vm.SelectedIngredients.Where(i => i.IngredientId > 0 && i.Quantity > 0))
        {
            recipe.RecipeIngredients.Add(new RecipeIngredient
            {
                IngredientId = item.IngredientId,
                Quantity = item.Quantity
            });
        }

        _context.Recipes.Add(recipe);
        await _context.SaveChangesAsync();
        TempData["Success"] = "Recette créée avec succès.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var recipe = await _context.Recipes
            .Include(r => r.RecipeIngredients)
            .FirstOrDefaultAsync(r => r.Id == id);

        if (recipe == null) return NotFound();

        LoadViewBags();
        var vm = new RecipeViewModel
        {
            Id = recipe.Id,
            Name = recipe.Name,
            Description = recipe.Description,
            Servings = recipe.Servings,
            Category = recipe.Category,
            CuisineType = recipe.CuisineType,
            Ingredients = GetIngredientItems(),
            SelectedIngredients = recipe.RecipeIngredients
                .Select(ri => new IngredientQuantityItem { IngredientId = ri.IngredientId, Quantity = ri.Quantity })
                .ToList()
        };

        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, RecipeViewModel vm)
    {
        if (id != vm.Id) return NotFound();

        if (!ModelState.IsValid)
        {
            vm.Ingredients = GetIngredientItems();
            LoadViewBags();
            return View(vm);
        }

        var recipe = await _context.Recipes
            .Include(r => r.RecipeIngredients)
            .FirstOrDefaultAsync(r => r.Id == id);

        if (recipe == null) return NotFound();

        recipe.Name = vm.Name;
        recipe.Description = vm.Description;
        recipe.Servings = vm.Servings;
        recipe.Category = vm.Category;
        recipe.CuisineType = vm.CuisineType;

        _context.RecipeIngredients.RemoveRange(recipe.RecipeIngredients);
        recipe.RecipeIngredients.Clear();

        foreach (var item in vm.SelectedIngredients.Where(i => i.IngredientId > 0 && i.Quantity > 0))
        {
            recipe.RecipeIngredients.Add(new RecipeIngredient
            {
                RecipeId = id,
                IngredientId = item.IngredientId,
                Quantity = item.Quantity
            });
        }

        await _context.SaveChangesAsync();
        TempData["Success"] = "Recette modifiée avec succès.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var recipe = await _context.Recipes
            .Include(r => r.RecipeIngredients)
                .ThenInclude(ri => ri.Ingredient)
            .FirstOrDefaultAsync(r => r.Id == id);

        if (recipe == null) return NotFound();
        return View(recipe);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var recipe = await _context.Recipes.FindAsync(id);
        if (recipe != null)
        {
            _context.Recipes.Remove(recipe);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Recette supprimée.";
        }
        return RedirectToAction(nameof(Index));
    }

    private List<SelectListItem> GetIngredientItems()
    {
        return _context.Ingredients
            .OrderBy(i => i.Name)
            .Select(i => new SelectListItem { Value = i.Id.ToString(), Text = $"{i.Name} ({i.CaloriesPerUnit} kcal/{i.Unit})" })
            .ToList();
    }

    private void LoadViewBags()
    {
        ViewBag.Categories = Enum.GetValues<MealCategory>()
            .Select(c => new SelectListItem { Value = ((int)c).ToString(), Text = GetCategoryLabel(c) });
        ViewBag.CuisineTypes = Enum.GetValues<CuisineType>()
            .Select(c => new SelectListItem { Value = ((int)c).ToString(), Text = GetCuisineLabel(c) });
    }

    public static string GetCategoryLabel(MealCategory c) => c switch
    {
        MealCategory.PetitDejeuner => "Petit-déjeuner",
        MealCategory.Dejeuner => "Déjeuner",
        MealCategory.Diner => "Dîner",
        MealCategory.Dessert => "Dessert",
        _ => c.ToString()
    };

    public static string GetCuisineLabel(CuisineType c) => c switch
    {
        CuisineType.Tunisienne => "Tunisienne",
        CuisineType.Francaise => "Française",
        CuisineType.Italienne => "Italienne",
        CuisineType.Mediterraneenne => "Méditerranéenne",
        CuisineType.Americaine => "Américaine",
        CuisineType.Asiatique => "Asiatique",
        CuisineType.Autre => "Autre",
        _ => c.ToString()
    };
}
