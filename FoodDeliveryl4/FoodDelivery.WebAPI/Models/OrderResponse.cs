namespace FoodDelivery.WebAPI.Models;

public class OrderResponse
{
    public int Id { get; set; }
    public string OrderDate { get; set; }
    public double TotalAmount { get; set; }
    public string DishNames { get; set; }
    public string DayOfWeek { get; set; }
}