using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace InventoryApp.Services
{
    public interface IExtendedService<T> : IGenericService<T> where T : class
    {
        Task<IEnumerable<TView>> GetViewDataAsync<TView>() where TView : class;
        Task<IEnumerable<TView>> GetViewDataAsync<TView>(Expression<Func<TView, bool>> predicate) where TView : class;
        Task<IEnumerable<T>> ExecuteStoredProcedureAsync(string procedureName, params SqlParameter[] parameters);
        Task<IEnumerable<TResult>> ExecuteStoredProcedureAsync<TResult>(string procedureName, params SqlParameter[] parameters) where TResult : class;
        Task<int> ExecuteStoredProcedureNonQueryAsync(string procedureName, params SqlParameter[] parameters);
        Task<object> ExecuteStoredProcedureScalarAsync(string procedureName, params SqlParameter[] parameters);
        Task<IEnumerable<T>> ExecuteRawSqlAsync(string sql, params object[] parameters);
        Task<IEnumerable<TResult>> ExecuteRawSqlAsync<TResult>(string sql, params object[] parameters) where TResult : class;
    }
}
