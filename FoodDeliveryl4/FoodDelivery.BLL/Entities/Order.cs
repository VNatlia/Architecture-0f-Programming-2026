namespace FoodDelivery.BLL.Entities;

public class Order
{
    public int Id { get; set; }
    public DateTime OrderDate { get; set; }
    public double TotalAmount { get; set; }
    public string DishNames { get; set; }
    public string DayOfWeek { get; set; }
}