namespace HR.LeaveManagement.Application.Contracts.Persistance;

public interface IGenericRepository<T> where T : class
{
    Task<T> GetAsyncById(int id);
    Task<IReadOnlyList<T>> GetAllAsync();
    Task<T> AddAsync(T entity);
    Task UpdateAsync(T entity);
    Task<bool> Exists(int id);
    Task DeleteAsync(T entity);
    
}
