using AutoMapper;
using FoodDelivery.BLL.DTOs;
using FoodDelivery.WebAPI.Models;

namespace FoodDelivery.WebAPI;

public class ApiMappingProfile : Profile
{
    public ApiMappingProfile()
    {

        CreateMap<CreateDishRequest, DishDTO>();
        CreateMap<DishDTO, DishResponse>();
        CreateMap<UpdateOrderRequest, OrderDTO>();

        CreateMap<OrderDTO, OrderResponse>()
            .ForMember(dest => dest.OrderDate, opt => opt.MapFrom(src => src.OrderDate.ToString("dd-MM-yyyy HH:mm")));
    }
}