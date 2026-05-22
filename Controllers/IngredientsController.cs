using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RecipeManager.Data;
using RecipeManager.Models;

namespace RecipeManager.Controllers;

public class IngredientsController : Controller
{
    private readonly AppDbContext _context;

    public IngredientsController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        return View(await _context.Ingredients.OrderBy(i => i.Name).ToListAsync());
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Ingredient ingredient)
    {
        if (!ModelState.IsValid) return View(ingredient);
        _context.Ingredients.Add(ingredient);
        await _context.SaveChangesAsync();
        TempData["Success"] = "Ingrédient ajouté avec succès.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var ingredient = await _context.Ingredients.FindAsync(id);
        if (ingredient == null) return NotFound();
        return View(ingredient);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Ingredient ingredient)
    {
        if (id != ingredient.Id) return NotFound();
        if (!ModelState.IsValid) return View(ingredient);

        _context.Update(ingredient);
        await _context.SaveChangesAsync();
        TempData["Success"] = "Ingrédient modifié avec succès.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var ingredient = await _context.Ingredients
            .Include(i => i.RecipeIngredients)
            .FirstOrDefaultAsync(i => i.Id == id);
        if (ingredient == null) return NotFound();
        return View(ingredient);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var ingredient = await _context.Ingredients.FindAsync(id);
        if (ingredient != null)
        {
            _context.Ingredients.Remove(ingredient);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Ingrédient supprimé.";
        }
        return RedirectToAction(nameof(Index));
    }
}
