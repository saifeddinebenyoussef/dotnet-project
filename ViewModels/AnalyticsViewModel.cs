namespace RecipeManager.ViewModels;

public class AnalyticsViewModel
{
    public int TotalRecipes { get; set; }
    public int TotalIngredients { get; set; }
    public List<CategoryStat> ByCategory { get; set; } = new();
    public List<CuisineStat> ByCuisine { get; set; } = new();
    public List<RecipeCalorieSummary> TopCaloric { get; set; } = new();
}

public class CategoryStat
{
    public string Label { get; set; } = string.Empty;
    public int Count { get; set; }
    public double AvgCalories { get; set; }
}

public class CuisineStat
{
    public string Label { get; set; } = string.Empty;
    public int Count { get; set; }
    public double AvgCaloriesPerPerson { get; set; }
}

public class RecipeCalorieSummary
{
    public string Name { get; set; } = string.Empty;
    public double TotalCalories { get; set; }
    public double CaloriesPerPerson { get; set; }
    public int Servings { get; set; }
    public string CategoryLabel { get; set; } = string.Empty;
    public string CuisineLabel { get; set; } = string.Empty;
}
