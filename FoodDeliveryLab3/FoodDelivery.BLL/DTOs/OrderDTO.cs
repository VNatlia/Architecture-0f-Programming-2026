namespace FoodDelivery.BLL.DTOs;

public class OrderDTO
{
    public int Id { get; set; }
    public DateTime OrderDate { get; set; }
    public double TotalAmount { get; set; }
    public string DishNames { get; set; }
    public string DayOfWeek { get; set; }
}