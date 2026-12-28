using ConsolesForever.Items.Food;

namespace ArcCreate.Foods;

internal static class CreateFoods
{
    internal static void Register()
    {
        CreateRegistry.AddItem("bar_of_chocolate", new FoodItem(6, 0.3f, false));
        CreateRegistry.AddItem("sweet_roll", new FoodItem(6, 0.8f, false));
        CreateRegistry.AddItem("chocolate_glazed_berries", new FoodItem(7, 0.8f, false));
        CreateRegistry.AddItem("honeyed_apple", new FoodItem(8, 0.8f, false));
        CreateRegistry.AddItem("builders_tea", new BuildersTeaItem());
    }
}
