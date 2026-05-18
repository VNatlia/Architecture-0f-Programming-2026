namespace FoodDelivery.BLL.Entities;

public class Dish
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public double Price { get; set; }
    public string Category { get; set; } = "";
    public DayOfWeek AvailableDay { get; set; }
    public bool IsComplexMeal { get; set; }
}