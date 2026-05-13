using AutoMapper;
using FoodDelivery.BLL.Entities;
using FoodDelivery.BLL.DTOs;

namespace FoodDelivery.BLL;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Dish, DishDTO>();
        CreateMap<Order, OrderDTO>();
    }
}