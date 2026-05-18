using FoodDelivery.BLL.DTOs;

namespace FoodDelivery.BLL.Interfaces;

public interface IMenuService
{
    Task<List<DishDTO>> GetAllDishesAsync();
    Task<DishDTO> GetDishByIdAsync(int id);
    Task AddDishAsync(DishDTO dish);
    Task UpdateDishAsync(int id, DishDTO dish);
    Task DeleteDishAsync(int id);

    Task<List<DishDTO>> GetMenuForDayAsync(DayOfWeek day, string searchQuery);
    Task<List<DayOfWeek>> GetDaysForDishAsync(string searchQuery);
}