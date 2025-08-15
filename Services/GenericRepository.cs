using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace InventoryApp.Services
{
    public class GenericRepository<TEntity> where TEntity : class
    {
        private readonly Database1Entities _context;
        private readonly DbSet<TEntity> _dbSet;

        public GenericRepository(Database1Entities context)
        {
            _context = context;
            _dbSet = _context.Set<TEntity>();
        }

        #region CRUD Sync
        public IEnumerable<TEntity> GetAll() => _dbSet.ToList();

        public IEnumerable<TEntity> Find(Expression<Func<TEntity, bool>> predicate) =>
            _dbSet.Where(predicate).ToList();

        public TEntity GetById(params object[] keyValues) =>
            _dbSet.Find(keyValues);

        public void Add(TEntity entity) => _dbSet.Add(entity);

        public void Update(TEntity entity) =>
            _context.Entry(entity).State = EntityState.Modified;

        public void Delete(TEntity entity) => _dbSet.Remove(entity);

        public void Save() => _context.SaveChanges();
        #endregion

        #region CRUD Async
        public async Task<List<TEntity>> GetAllAsync() =>
            await _dbSet.ToListAsync();

        public async Task<List<TEntity>> FindAsync(Expression<Func<TEntity, bool>> predicate) =>
            await _dbSet.Where(predicate).ToListAsync();

        public async Task<TEntity> GetByIdAsync(params object[] keyValues) =>
            await _dbSet.FindAsync(keyValues);

        public async Task AddAsync(TEntity entity)
        {
            _dbSet.Add(entity);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(TEntity entity)
        {
            _context.Entry(entity).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(TEntity entity)
        {
            _dbSet.Remove(entity);
            await _context.SaveChangesAsync();
        }
        #endregion

        #region Stored Procedure & Views
        // اجرای پروسیجر با خروجی لیست
        public List<T> ExecuteStoredProcedure<T>(string procedureName, params object[] parameters) where T : class
        {
            return _context.Database.SqlQuery<T>(procedureName, parameters).ToList();
        }

        // اجرای پروسیجر Async
        public async Task<List<T>> ExecuteStoredProcedureAsync<T>(string procedureName, params object[] parameters) where T : class
        {
            return await _context.Database.SqlQuery<T>(procedureName, parameters).ToListAsync();
        }

        // خواندن View
        public IQueryable<TEntity> FromView(string viewName)
        {
            return _context.Set<TEntity>().SqlQuery($"SELECT * FROM {viewName}").AsQueryable();
        }
        #endregion
    }
}
