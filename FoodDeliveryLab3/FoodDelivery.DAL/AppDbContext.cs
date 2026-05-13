using Microsoft.EntityFrameworkCore;
using FoodDelivery.BLL.Entities;

namespace FoodDelivery.DAL;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Dish> Dishes { get; set; }
    public DbSet<Order> Orders { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Dish>().HasData(
            // понеділок
            new Dish { Id = 1, Name = "Борщ український з пампушками", Category = "Суп", Price = 85, AvailableDay = DayOfWeek.Monday, IsComplexMeal = false },
            new Dish { Id = 2, Name = "Котлета по-київськи", Category = "Друге", Price = 130, AvailableDay = DayOfWeek.Monday, IsComplexMeal = false },
            new Dish { Id = 3, Name = "Салат 'Цезар'", Category = "Салат", Price = 110, AvailableDay = DayOfWeek.Monday, IsComplexMeal = false },
            new Dish { Id = 4, Name = "Комплекс 'Студентський' (Борщ + Пюре + Чай)", Category = "Комплекс", Price = 160, AvailableDay = DayOfWeek.Monday, IsComplexMeal = true },
            
            // вівторок
            new Dish { Id = 5, Name = "Грибний крем-суп", Category = "Суп", Price = 95, AvailableDay = DayOfWeek.Tuesday, IsComplexMeal = false },
            new Dish { Id = 6, Name = "Паста Карбонара", Category = "Друге", Price = 150, AvailableDay = DayOfWeek.Tuesday, IsComplexMeal = false },
            new Dish { Id = 7, Name = "Чізкейк", Category = "Десерт", Price = 90, AvailableDay = DayOfWeek.Tuesday, IsComplexMeal = false },
            new Dish { Id = 8, Name = "Комплекс 'Італійський' (Суп + Паста)", Category = "Комплекс", Price = 210, AvailableDay = DayOfWeek.Tuesday, IsComplexMeal = true },
            
            // середа
            new Dish { Id = 9, Name = "Солянка м'ясна", Category = "Суп", Price = 100, AvailableDay = DayOfWeek.Wednesday, IsComplexMeal = false },
            new Dish { Id = 10, Name = "Стейк із лосося з рисом", Category = "Друге", Price = 250, AvailableDay = DayOfWeek.Wednesday, IsComplexMeal = false },
            new Dish { Id = 11, Name = "Сік апельсиновий", Category = "Напій", Price = 40, AvailableDay = DayOfWeek.Wednesday, IsComplexMeal = false },
            new Dish { Id = 12, Name = "Комплекс 'Морський' (Солянка + Риба)", Category = "Комплекс", Price = 300, AvailableDay = DayOfWeek.Wednesday, IsComplexMeal = true },
            
            // четвер
            new Dish { Id = 13, Name = "Курячий бульйон", Category = "Суп", Price = 70, AvailableDay = DayOfWeek.Thursday, IsComplexMeal = false },
            new Dish { Id = 14, Name = "Піца 'Маргарита'", Category = "Друге", Price = 180, AvailableDay = DayOfWeek.Thursday, IsComplexMeal = false },
            new Dish { Id = 15, Name = "Кока-Кола 0.5", Category = "Напій", Price = 35, AvailableDay = DayOfWeek.Thursday, IsComplexMeal = false },
            new Dish { Id = 16, Name = "Комплекс 'Швидкий' (Піца + Кола)", Category = "Комплекс", Price = 200, AvailableDay = DayOfWeek.Thursday, IsComplexMeal = true },
            
            // пʼятниця
            new Dish { Id = 17, Name = "Сирний суп", Category = "Суп", Price = 90, AvailableDay = DayOfWeek.Friday, IsComplexMeal = false },
            new Dish { Id = 18, Name = "Суші сет 'Філадельфія'", Category = "Друге", Price = 350, AvailableDay = DayOfWeek.Friday, IsComplexMeal = false },
            new Dish { Id = 19, Name = "Зелений чай", Category = "Напій", Price = 30, AvailableDay = DayOfWeek.Friday, IsComplexMeal = false },
            new Dish { Id = 20, Name = "Комплекс 'Азійський' (Суп + Суші + Чай)", Category = "Комплекс", Price = 420, AvailableDay = DayOfWeek.Friday, IsComplexMeal = true },

            // субота
            new Dish { Id = 21, Name = "Бургер з яловичиною", Category = "Друге", Price = 170, AvailableDay = DayOfWeek.Saturday, IsComplexMeal = false },
            new Dish { Id = 22, Name = "Картопля фрі", Category = "Гарнір", Price = 60, AvailableDay = DayOfWeek.Saturday, IsComplexMeal = false },
            new Dish { Id = 23, Name = "Мілкшейк", Category = "Напій", Price = 80, AvailableDay = DayOfWeek.Saturday, IsComplexMeal = false },
            new Dish { Id = 24, Name = "Комплекс 'Вихідний' (Бургер + Фрі + Напій)", Category = "Комплекс", Price = 280, AvailableDay = DayOfWeek.Saturday, IsComplexMeal = true },

            // неділя
            new Dish { Id = 25, Name = "Млинці з сиром", Category = "Сніданок", Price = 95, AvailableDay = DayOfWeek.Sunday, IsComplexMeal = false },
            new Dish { Id = 26, Name = "Омлет з беконом", Category = "Сніданок", Price = 110, AvailableDay = DayOfWeek.Sunday, IsComplexMeal = false },
            new Dish { Id = 27, Name = "Кава Лате", Category = "Напій", Price = 55, AvailableDay = DayOfWeek.Sunday, IsComplexMeal = false },
            new Dish { Id = 28, Name = "Комплекс 'Ранок' (Омлет + Кава)", Category = "Комплекс", Price = 140, AvailableDay = DayOfWeek.Sunday, IsComplexMeal = true }
        );
    }
}