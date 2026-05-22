using Microsoft.EntityFrameworkCore;
using RecipeManager.Models;

namespace RecipeManager.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Ingredient> Ingredients => Set<Ingredient>();
    public DbSet<Recipe> Recipes => Set<Recipe>();
    public DbSet<RecipeIngredient> RecipeIngredients => Set<RecipeIngredient>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<RecipeIngredient>()
            .HasKey(ri => new { ri.RecipeId, ri.IngredientId });

        modelBuilder.Entity<RecipeIngredient>()
            .HasOne(ri => ri.Recipe)
            .WithMany(r => r.RecipeIngredients)
            .HasForeignKey(ri => ri.RecipeId);

        modelBuilder.Entity<RecipeIngredient>()
            .HasOne(ri => ri.Ingredient)
            .WithMany(i => i.RecipeIngredients)
            .HasForeignKey(ri => ri.IngredientId);

        SeedData(modelBuilder);
    }

    private static void SeedData(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Ingredient>().HasData(
            new Ingredient { Id = 1, Name = "Farine", CaloriesPerUnit = 364, Unit = "100g" },
            new Ingredient { Id = 2, Name = "Sucre", CaloriesPerUnit = 387, Unit = "100g" },
            new Ingredient { Id = 3, Name = "Huile d'olive", CaloriesPerUnit = 884, Unit = "100ml" },
            new Ingredient { Id = 4, Name = "Œuf", CaloriesPerUnit = 78, Unit = "pièce" },
            new Ingredient { Id = 5, Name = "Lait", CaloriesPerUnit = 61, Unit = "100ml" },
            new Ingredient { Id = 6, Name = "Tomate", CaloriesPerUnit = 18, Unit = "pièce" },
            new Ingredient { Id = 7, Name = "Oignon", CaloriesPerUnit = 40, Unit = "pièce" },
            new Ingredient { Id = 8, Name = "Ail", CaloriesPerUnit = 4, Unit = "gousse" },
            new Ingredient { Id = 9, Name = "Poulet", CaloriesPerUnit = 165, Unit = "100g" },
            new Ingredient { Id = 10, Name = "Pâtes", CaloriesPerUnit = 371, Unit = "100g" }
        );

        modelBuilder.Entity<Recipe>().HasData(
            new Recipe
            {
                Id = 1, Name = "Chorba Tunisienne", Servings = 4,
                Category = MealCategory.Dejeuner, CuisineType = CuisineType.Tunisienne,
                Description = "Soupe traditionnelle tunisienne aux légumes et pâtes"
            },
            new Recipe
            {
                Id = 2, Name = "Pâtes à la Bolognaise", Servings = 2,
                Category = MealCategory.Diner, CuisineType = CuisineType.Italienne,
                Description = "Pâtes avec sauce bolognaise classique"
            }
        );

        modelBuilder.Entity<RecipeIngredient>().HasData(
            new RecipeIngredient { RecipeId = 1, IngredientId = 6, Quantity = 3 },
            new RecipeIngredient { RecipeId = 1, IngredientId = 7, Quantity = 2 },
            new RecipeIngredient { RecipeId = 1, IngredientId = 8, Quantity = 3 },
            new RecipeIngredient { RecipeId = 1, IngredientId = 10, Quantity = 1 },
            new RecipeIngredient { RecipeId = 2, IngredientId = 10, Quantity = 2 },
            new RecipeIngredient { RecipeId = 2, IngredientId = 6, Quantity = 4 },
            new RecipeIngredient { RecipeId = 2, IngredientId = 7, Quantity = 1 }
        );
    }
}
