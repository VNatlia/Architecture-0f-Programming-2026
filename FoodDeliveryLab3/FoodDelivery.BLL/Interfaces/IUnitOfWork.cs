namespace FoodDelivery.BLL.Interfaces;

public interface IUnitOfWork 
{
    Task SaveChangesAsync();
}