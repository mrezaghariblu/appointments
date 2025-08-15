using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace InventoryApp.Repositories
{
    public interface IExtendedRepository<T> : IGenericRepository<T> where T : class
    {
        // برای View ها
        Task<IEnumerable<TView>> GetViewDataAsync<TView>() where TView : class;
        Task<IEnumerable<TView>> GetViewDataAsync<TView>(Expression<Func<TView, bool>> predicate) where TView : class;

        // برای Stored Procedure ها
        Task<IEnumerable<T>> ExecuteStoredProcedureAsync(string procedureName, params SqlParameter[] parameters);
        Task<IEnumerable<TResult>> ExecuteStoredProcedureAsync<TResult>(string procedureName, params SqlParameter[] parameters) where TResult : class;
        Task<int> ExecuteStoredProcedureNonQueryAsync(string procedureName, params SqlParameter[] parameters);
        Task<object> ExecuteStoredProcedureScalarAsync(string procedureName, params SqlParameter[] parameters);

        // برای Raw SQL Query ها
        Task<IEnumerable<T>> ExecuteRawSqlAsync(string sql, params object[] parameters);
        Task<IEnumerable<TResult>> ExecuteRawSqlAsync<TResult>(string sql, params object[] parameters) where TResult : class;
    }
}
