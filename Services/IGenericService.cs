using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace InventoryApp.Services
{

    public interface IGenericService<T> where T : class
    {
        Task<IEnumerable<T>> GetAllAsync();
        Task<T> GetByIdAsync(object id);
        Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate);
        Task<T> AddAsync(T entity);
        Task<T> UpdateAsync(T entity);
        Task DeleteAsync(object id);
        Task DeleteAsync(T entity);
        Task<bool> ExistsAsync(object id);
        Task<int> CountAsync();
        Task<int> CountAsync(Expression<Func<T, bool>> predicate);
    }
    //public interface IGenericService<TEntity> where TEntity : class
    //{
    //    IEnumerable<TEntity> GetAll();
    //    IEnumerable<TEntity> Find(Expression<Func<TEntity, bool>> predicate);
    //    TEntity GetById(params object[] keyValues);
    //    void Add(TEntity entity);
    //    void Update(TEntity entity);
    //    void Delete(TEntity entity);

    //    Task<List<TEntity>> GetAllAsync();
    //    Task<List<TEntity>> FindAsync(Expression<Func<TEntity, bool>> predicate);
    //    Task<TEntity> GetByIdAsync(params object[] keyValues);
    //    Task AddAsync(TEntity entity);
    //    Task UpdateAsync(TEntity entity);
    //    Task DeleteAsync(TEntity entity);
    //}
}
