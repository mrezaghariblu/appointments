using InventoryApp.Repositories;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace InventoryApp.Services
{
    public class ExtendedService<T> : GenericService<T>, IExtendedService<T> where T : class
    {
        protected readonly IExtendedRepository<T> _extendedRepository;

        public ExtendedService(IUnitOfWork unitOfWork) : base(unitOfWork)
        {
            _extendedRepository = _unitOfWork.GetExtendedRepository<T>();
        }

        public virtual async Task<IEnumerable<TView>> GetViewDataAsync<TView>() where TView : class
        {
            return await _extendedRepository.GetViewDataAsync<TView>();
        }

        public virtual async Task<IEnumerable<TView>> GetViewDataAsync<TView>(Expression<Func<TView, bool>> predicate) where TView : class
        {
            return await _extendedRepository.GetViewDataAsync(predicate);
        }

        public virtual async Task<IEnumerable<T>> ExecuteStoredProcedureAsync(string procedureName, params SqlParameter[] parameters)
        {
            return await _extendedRepository.ExecuteStoredProcedureAsync(procedureName, parameters);
        }

        public virtual async Task<IEnumerable<TResult>> ExecuteStoredProcedureAsync<TResult>(string procedureName, params SqlParameter[] parameters) where TResult : class
        {
            return await _extendedRepository.ExecuteStoredProcedureAsync<TResult>(procedureName, parameters);
        }

        public virtual async Task<int> ExecuteStoredProcedureNonQueryAsync(string procedureName, params SqlParameter[] parameters)
        {
            return await _extendedRepository.ExecuteStoredProcedureNonQueryAsync(procedureName, parameters);
        }

        public virtual async Task<object> ExecuteStoredProcedureScalarAsync(string procedureName, params SqlParameter[] parameters)
        {
            return await _extendedRepository.ExecuteStoredProcedureScalarAsync(procedureName, parameters);
        }

        public virtual async Task<IEnumerable<T>> ExecuteRawSqlAsync(string sql, params object[] parameters)
        {
            return await _extendedRepository.ExecuteRawSqlAsync(sql, parameters);
        }

        public virtual async Task<IEnumerable<TResult>> ExecuteRawSqlAsync<TResult>(string sql, params object[] parameters) where TResult : class
        {
            return await _extendedRepository.ExecuteRawSqlAsync<TResult>(sql, parameters);
        }
    }
}
