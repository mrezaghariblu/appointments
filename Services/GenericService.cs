using InventoryApp.Repositories;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace InventoryApp.Services
{


    public class GenericService<T> : IGenericService<T> where T : class
    {
        protected readonly IUnitOfWork _unitOfWork;
        protected readonly IGenericRepository<T> _repository;

        public GenericService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
            _repository = _unitOfWork.GetRepository<T>();
        }

        public virtual async Task<IEnumerable<T>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }

        public virtual async Task<T> GetByIdAsync(object id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public virtual async Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate)
        {
            return await _repository.FindAsync(predicate);
        }

        public virtual async Task<T> AddAsync(T entity)
        {
            var result = await _repository.AddAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            return result;
        }

        public virtual async Task<T> UpdateAsync(T entity)
        {
            var result = await _repository.UpdateAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            return result;
        }

        public virtual async Task DeleteAsync(object id)
        {
            await _repository.DeleteAsync(id);
            await _unitOfWork.SaveChangesAsync();
        }

        public virtual async Task DeleteAsync(T entity)
        {
            await _repository.DeleteAsync(entity);
            await _unitOfWork.SaveChangesAsync();
        }

        public virtual async Task<bool> ExistsAsync(object id)
        {
            return await _repository.ExistsAsync(id);
        }

        public virtual async Task<int> CountAsync()
        {
            return await _repository.CountAsync();
        }

        public virtual async Task<int> CountAsync(Expression<Func<T, bool>> predicate)
        {
            return await _repository.CountAsync(predicate);
        }
    }

    //public class GenericService<TEntity> : IGenericService<TEntity> where TEntity : class
    //{
    //    private readonly GenericRepository<TEntity> _repository;

    //    public GenericService(Database1Entities context)
    //    {
    //        _repository = new GenericRepository<TEntity>(context);
    //    }

    //    #region Sync
    //    public IEnumerable<TEntity> GetAll() => _repository.GetAll();
    //    public IEnumerable<TEntity> Find(Expression<Func<TEntity, bool>> predicate) => _repository.Find(predicate);
    //    public TEntity GetById(params object[] keyValues) => _repository.GetById(keyValues);
    //    public void Add(TEntity entity)
    //    {
    //        _repository.Add(entity);
    //        _repository.Save();
    //    }
    //    public void Update(TEntity entity)
    //    {
    //        _repository.Update(entity);
    //        _repository.Save();
    //    }
    //    public void Delete(TEntity entity)
    //    {
    //        _repository.Delete(entity);
    //        _repository.Save();
    //    }
    //    #endregion

    //    #region Async
    //    public async Task<List<TEntity>> GetAllAsync() => await _repository.GetAllAsync();
    //    public async Task<List<TEntity>> FindAsync(Expression<Func<TEntity, bool>> predicate) => await _repository.FindAsync(predicate);
    //    public async Task<TEntity> GetByIdAsync(params object[] keyValues) => await _repository.GetByIdAsync(keyValues);
    //    public async Task AddAsync(TEntity entity) => await _repository.AddAsync(entity);
    //    public async Task UpdateAsync(TEntity entity) => await _repository.UpdateAsync(entity);
    //    public async Task DeleteAsync(TEntity entity) => await _repository.DeleteAsync(entity);
    //    #endregion
    //}
}
