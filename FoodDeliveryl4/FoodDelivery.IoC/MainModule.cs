using Autofac;
using FoodDelivery.BLL.Interfaces;
using FoodDelivery.DAL;
using FoodDelivery.BLL.Services;
using Microsoft.EntityFrameworkCore;
using FoodDelivery.DAL.Repositories;

namespace FoodDelivery.IoC;

public class MainModule : Module
{
    protected override void Load(ContainerBuilder builder)
    {
        DbContextOptions<AppDbContext> options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase("FoodDeliveryDB")
            .Options;

        builder.RegisterGeneric(typeof(GenericRepository<>))
               .As(typeof(IRepository<>))
               .InstancePerLifetimeScope();

        builder.Register(c => new AppDbContext(options)).InstancePerLifetimeScope();
        
        builder.RegisterType<UnitOfWork>().As<IUnitOfWork>().InstancePerLifetimeScope();
        builder.RegisterType<MenuService>().As<IMenuService>().InstancePerLifetimeScope();
        builder.RegisterType<OrderService>().As<IOrderService>().InstancePerLifetimeScope();
    }
}