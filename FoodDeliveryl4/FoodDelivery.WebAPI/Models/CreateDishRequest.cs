namespace FoodDelivery.WebAPI.Models;

public class CreateDishRequest
{
    public string Name { get; set; }
    public string Category { get; set; }
    public double Price { get; set; }
    public bool IsComplexMeal { get; set; }
}