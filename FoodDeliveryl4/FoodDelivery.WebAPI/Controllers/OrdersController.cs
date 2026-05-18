using Microsoft.AspNetCore.Mvc;
using AutoMapper;
using FoodDelivery.BLL.Interfaces;
using FoodDelivery.BLL.DTOs;
using FoodDelivery.WebAPI.Models;

namespace FoodDelivery.WebAPI.Controllers;

[ApiController]
[Route("api/orders")]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orderService;
    private readonly IMapper _mapper;

    public OrdersController(IOrderService orderService, IMapper mapper)
    {
        _orderService = orderService;
        _mapper = mapper;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        List<OrderDTO> orders = await _orderService.GetAllOrdersAsync();
        List<OrderResponse> response = _mapper.Map<List<OrderResponse>>(orders);
        return Ok(response);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        try
        {
            OrderDTO order = await _orderService.GetOrderByIdAsync(id);
            OrderResponse response = _mapper.Map<OrderResponse>(order);
            return Ok(response);
        }
        catch (Exception ex)
        {
            return NotFound(new { ex.Message });
        }
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateOrderRequest request)
    {
        try
        {
            double totalPrice = await _orderService.CreateOrderAsync(request.DishIds);
            return StatusCode(201, new { Message = "Замовлення створено успішно", TotalPrice = totalPrice });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { ex.Message });
        }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, UpdateOrderRequest request)
    {
        try
        {
            OrderDTO orderDto = _mapper.Map<OrderDTO>(request);
            orderDto.Id = id;
            await _orderService.UpdateOrderAsync(id, orderDto);
            return Ok(new { Message = "Замовлення відредаговано успішно" });
        }
        catch (Exception ex)
        {
            return NotFound(new { ex.Message });
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            await _orderService.DeleteOrderAsync(id);
            return NoContent();
        }
        catch (Exception ex)
        {
            return NotFound(new { ex.Message });
        }
    }
}