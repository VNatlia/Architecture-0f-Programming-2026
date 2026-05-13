using System.Linq.Expressions;

namespace FoodDelivery.BLL.Interfaces;

public interface IRepository<T> where T : class
{
    Task<List<T>> GetAllAsync();
    Task<List<T>> FindAsync(Expression<Func<T, bool>> predicate);
    Task AddAsync(T entity);
    Task<T> GetByIdAsync(int id);
    void Remove(T entity); 
}