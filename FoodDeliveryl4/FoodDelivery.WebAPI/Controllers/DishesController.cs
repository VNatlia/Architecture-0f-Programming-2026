using Microsoft.AspNetCore.Mvc;
using AutoMapper;
using FoodDelivery.BLL.Interfaces;
using FoodDelivery.BLL.DTOs;
using FoodDelivery.WebAPI.Models;

namespace FoodDelivery.WebAPI.Controllers;

[ApiController]
[Route("api/dishes")]
public class DishesController : ControllerBase
{
    private readonly IMenuService _menuService;
    private readonly IMapper _mapper;

    public DishesController(IMenuService menuService, IMapper mapper)
    {
        _menuService = menuService;
        _mapper = mapper;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        List<DishDTO> dishes = await _menuService.GetAllDishesAsync();
        List<DishResponse> response = _mapper.Map<List<DishResponse>>(dishes);
        return Ok(response);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        try
        {
            DishDTO dish = await _menuService.GetDishByIdAsync(id);
            DishResponse response = _mapper.Map<DishResponse>(dish);
            return Ok(response);
        }
        catch (Exception ex)
        {
            return NotFound(new { ex.Message });
        }
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateDishRequest request)
    {
        try
        {
            DishDTO dishDto = _mapper.Map<DishDTO>(request);
            await _menuService.AddDishAsync(dishDto);
            return StatusCode(201, new { Message = "Страва створена успішно" });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { ex.Message });
        }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, CreateDishRequest request)
    {
        try
        {
            DishDTO dishDto = _mapper.Map<DishDTO>(request);
            dishDto.Id = id;
            await _menuService.UpdateDishAsync(id, dishDto);
            return Ok(new { Message = "Страва створена успішно" });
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
            await _menuService.DeleteDishAsync(id);
            return NoContent();
        }
        catch (Exception ex)
        {
            return NotFound(new { ex.Message });
        }
    }
}