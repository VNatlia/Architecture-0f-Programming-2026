using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using FoodDelivery.DAL;
using FoodDelivery.BLL.Interfaces;
using FoodDelivery.BLL.Services;
using FoodDelivery.BLL;
using FoodDelivery.DAL.Repositories;

namespace FoodDelivery.IoC;

public static class DependencyContainer
{
    public static void RegisterServices(IServiceCollection services)
    {
        services.AddDbContext<AppDbContext>(options =>
        {
            options.UseInMemoryDatabase("FoodDeliveryDB");
        });

        services.AddScoped(typeof(IRepository<>), typeof(GenericRepository<>));

        services.AddScoped<IUnitOfWork, UnitOfWork>();

        services.AddScoped<MenuService>();

        services.AddScoped<OrderService>();

        services.AddAutoMapper(cfg =>
        {
            cfg.AddProfile<MappingProfile>();
        });
    }
}