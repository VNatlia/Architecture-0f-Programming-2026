namespace FoodDelivery.WebAPI.Models;

public class UpdateOrderRequest
{
    public DateTime OrderDate { get; set; }
    public double TotalAmount { get; set; }
    public string DishNames { get; set; }
    public string DayOfWeek { get; set; }
}