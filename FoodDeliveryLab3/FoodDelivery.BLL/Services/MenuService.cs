using AutoMapper;
using FoodDelivery.BLL.Interfaces;
using FoodDelivery.BLL.DTOs;
using FoodDelivery.BLL.Entities;

namespace FoodDelivery.BLL.Services;

public class MenuService
{
    private readonly IRepository<Dish> _dishRepository;
    private readonly IMapper _mapper;

    public MenuService(IRepository<Dish> dishRepository, IMapper mapper)
    {
        _dishRepository = dishRepository;
        _mapper = mapper;
    }

    public async Task<List<DishDTO>> GetMenuForDayAsync(DayOfWeek day, string searchQuery)
    {
        List<Dish> dishesForDay = await _dishRepository.FindAsync(dish => dish.AvailableDay == day);

        if (!string.IsNullOrWhiteSpace(searchQuery))
        {
            string lowerSearch = searchQuery.ToLower();
            dishesForDay = dishesForDay.Where(dish =>
                dish.Name.ToLower().Contains(lowerSearch) ||
                dish.Category.ToLower().Contains(lowerSearch)).ToList();
        }

        return _mapper.Map<List<DishDTO>>(dishesForDay);
    }

    public async Task<List<DayOfWeek>> GetDaysForDishAsync(string searchQuery)
    {
        if (string.IsNullOrWhiteSpace(searchQuery)) return new List<DayOfWeek>();

        string lowerSearch = searchQuery.ToLower();
        List<Dish> foundDishes = await _dishRepository.FindAsync(dish =>
            dish.Name.ToLower().Contains(lowerSearch) ||
            dish.Category.ToLower().Contains(lowerSearch));

        return foundDishes.Select(day => day.AvailableDay).Distinct().ToList();
    }
}