namespace FoodDelivery.WebAPI.Models;

public class CreateOrderRequest
{
    public List<int> DishIds { get; set; } = new();
}