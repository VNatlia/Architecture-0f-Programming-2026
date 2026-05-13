namespace FoodDelivery.BLL.DTOs;

public class DishDTO
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public double Price { get; set; }
    public string Category { get; set; } = "";
    public bool IsComplexMeal { get; set; }
}