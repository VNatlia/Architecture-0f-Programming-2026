using AutoMapper;
using FoodDelivery.BLL.Interfaces;
using FoodDelivery.BLL.DTOs;
using FoodDelivery.BLL.Entities;

namespace FoodDelivery.BLL.Services;

public class OrderService : IOrderService
{
    private readonly IRepository<Order> _orderRepository;
    private readonly IRepository<Dish> _dishRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public OrderService(
        IRepository<Order> orderRepository,
        IRepository<Dish> dishRepository,
        IUnitOfWork unitOfWork,
        IMapper mapper)
    {
        _orderRepository = orderRepository;
        _dishRepository = dishRepository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<List<OrderDTO>> GetAllOrdersAsync()
    {
        List<Order> allOrders = await _orderRepository.GetAllAsync();
        List<Order> sortedOrders = allOrders.OrderByDescending(o => o.OrderDate).ToList();
        return _mapper.Map<List<OrderDTO>>(sortedOrders);
    }

    public async Task<OrderDTO> GetOrderByIdAsync(int id)
    {
        Order order = await _orderRepository.GetByIdAsync(id);
        if (order == null)
        {
            throw new Exception("Замовлення не знайдено.");
        }
        return _mapper.Map<OrderDTO>(order);
    }

    public async Task<double> CreateOrderAsync(List<int> selectedDishIds)
    {
        if (selectedDishIds == null || selectedDishIds.Count == 0)
        {
            return 0;
        }

        List<Dish> allDishesInDb = await _dishRepository.GetAllAsync();
        List<Dish> selectedDishes = allDishesInDb.Where(d => selectedDishIds.Contains(d.Id)).ToList();
        List<string> namesList = selectedDishes.Select(d => d.Name).ToList();

        bool userSelectedComplex = selectedDishes.Any(d => d.IsComplexMeal);
        bool userSelectedIndividual = selectedDishes.Any(d => !d.IsComplexMeal);

        if (userSelectedComplex && userSelectedIndividual)
        {
            throw new InvalidOperationException("Не можна замовляти комплексний обід разом з окремими стравами.");
        }

        double totalPrice = selectedDishes.Sum(d => d.Price);

        Order newOrder = new Order
        {
            OrderDate = DateTime.Now,
            TotalAmount = totalPrice,
            DishNames = string.Join(", ", namesList),
            DayOfWeek = selectedDishes.First().AvailableDay.ToString()
        };

        await _orderRepository.AddAsync(newOrder);
        await _unitOfWork.SaveChangesAsync();

        return totalPrice;
    }

    public async Task UpdateOrderAsync(int id, OrderDTO orderDto)
    {
        Order existingOrder = await _orderRepository.GetByIdAsync(id);
        if (existingOrder == null)
        {
            throw new Exception("Замовлення не знайдено.");
        }

        _mapper.Map(orderDto, existingOrder);
        _orderRepository.Update(existingOrder);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task DeleteOrderAsync(int id)
    {
        Order orderToDelete = await _orderRepository.GetByIdAsync(id);
        if (orderToDelete == null)
        {
            throw new Exception("Замовлення не знайдено або його вже було скасовано.");
        }

        _orderRepository.Remove(orderToDelete);
        await _unitOfWork.SaveChangesAsync();
    }
}