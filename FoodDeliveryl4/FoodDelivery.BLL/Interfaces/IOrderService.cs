using FoodDelivery.BLL.DTOs;

namespace FoodDelivery.BLL.Interfaces;

public interface IOrderService
{
    Task<List<OrderDTO>> GetAllOrdersAsync();
    Task<OrderDTO> GetOrderByIdAsync(int id);
    Task<double> CreateOrderAsync(List<int> selectedDishIds);
    Task UpdateOrderAsync(int id, OrderDTO order);
    Task DeleteOrderAsync(int id);
}