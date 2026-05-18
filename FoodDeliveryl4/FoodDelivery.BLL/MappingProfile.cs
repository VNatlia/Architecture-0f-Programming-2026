using AutoMapper;
using FoodDelivery.BLL.Entities;
using FoodDelivery.BLL.DTOs;

namespace FoodDelivery.BLL;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Dish, DishDTO>().ReverseMap();
        CreateMap<Order, OrderDTO>().ReverseMap();
        
        CreateMap<OrderDTO, Order>()
        .ForMember(dest => dest.Id, opt => opt.Ignore());
    }
}