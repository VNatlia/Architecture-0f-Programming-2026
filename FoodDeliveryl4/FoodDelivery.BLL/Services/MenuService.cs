using AutoMapper;
using FoodDelivery.BLL.Interfaces;
using FoodDelivery.BLL.DTOs;
using FoodDelivery.BLL.Entities;

namespace FoodDelivery.BLL.Services;

public class MenuService : IMenuService
{
    private readonly IRepository<Dish> _dishRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public MenuService(
        IRepository<Dish> dishRepository,
        IUnitOfWork unitOfWork,
        IMapper mapper)
    {
        _dishRepository = dishRepository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<List<DishDTO>> GetAllDishesAsync()
    {
        List<Dish> dishes = await _dishRepository.GetAllAsync();
        return _mapper.Map<List<DishDTO>>(dishes);
    }

    public async Task<DishDTO> GetDishByIdAsync(int id)
    {
        Dish dish = await _dishRepository.GetByIdAsync(id);
        if (dish == null)
        {
            throw new Exception("Страву не знайдено.");
        }
        return _mapper.Map<DishDTO>(dish);
    }

    public async Task AddDishAsync(DishDTO dishDto)
    {
        IEnumerable<Dish> existingDishes = await _dishRepository.FindAsync(d => d.Name.ToLower() == dishDto.Name.ToLower());
        if (existingDishes.Any())
        {
            throw new InvalidOperationException("Страва з такою назвою вже існує в меню.");
        }

        Dish dish = _mapper.Map<Dish>(dishDto);
        await _dishRepository.AddAsync(dish);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task UpdateDishAsync(int id, DishDTO dishDto)
    {
        Dish existingDish = await _dishRepository.GetByIdAsync(id);
        if (existingDish == null)
        {
            throw new Exception("Страву не знайдено.");
        }

        _mapper.Map(dishDto, existingDish);
        _dishRepository.Update(existingDish);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task DeleteDishAsync(int id)
    {
        Dish dish = await _dishRepository.GetByIdAsync(id);
        if (dish == null)
        {
            throw new Exception("Страву не знайдено або її вже було видалено.");
        }

        _dishRepository.Remove(dish);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task<List<DishDTO>> GetMenuForDayAsync(DayOfWeek day, string searchQuery)
    {
        IEnumerable<Dish> dishes;

        if (string.IsNullOrWhiteSpace(searchQuery))
        {
            dishes = await _dishRepository.FindAsync(d => d.AvailableDay == day);
        }
        else
        {
            dishes = await _dishRepository.FindAsync(d => d.AvailableDay == day && d.Name.ToLower().Contains(searchQuery.ToLower()));
        }

        List<Dish> dishList = dishes.ToList();
        return _mapper.Map<List<DishDTO>>(dishList);
    }

    public async Task<List<DayOfWeek>> GetDaysForDishAsync(string searchQuery)
    {
        IEnumerable<Dish> dishes;

        if (string.IsNullOrWhiteSpace(searchQuery))
        {
            dishes = await _dishRepository.GetAllAsync();
        }
        else
        {
            dishes = await _dishRepository.FindAsync(d => d.Name.ToLower().Contains(searchQuery.ToLower()));
        }

        List<DayOfWeek> days = dishes.Select(d => d.AvailableDay).Distinct().ToList();
        return days;
    }
}