using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Data.SqlClient;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace InventoryApp.Repositories
{
    public class ExtendedRepository<T> : GenericRepository<T>, IExtendedRepository<T> where T : class
    {
        public ExtendedRepository(DbContext context) : base(context)
        {
        }

        // برای دسترسی به View ها
        public virtual async Task<IEnumerable<TView>> GetViewDataAsync<TView>() where TView : class
        {
            return await _context.Set<TView>().ToListAsync();
        }

        public virtual async Task<IEnumerable<TView>> GetViewDataAsync<TView>(Expression<Func<TView, bool>> predicate) where TView : class
        {
            return await _context.Set<TView>().Where(predicate).ToListAsync();
        }

        // اجرای Stored Procedure که Entity برمی‌گردونه
        public virtual async Task<IEnumerable<T>> ExecuteStoredProcedureAsync(string procedureName, params SqlParameter[] parameters)
        {
            var sql = BuildStoredProcedureCall(procedureName, parameters);
            return await _context.Database.SqlQuery<T>(sql, parameters).ToListAsync();
        }

        // اجرای Stored Procedure که نوع دلخواه برمی‌گردونه
        public virtual async Task<IEnumerable<TResult>> ExecuteStoredProcedureAsync<TResult>(string procedureName, params SqlParameter[] parameters) where TResult : class
        {
            var sql = BuildStoredProcedureCall(procedureName, parameters);
            return await _context.Database.SqlQuery<TResult>(sql, parameters).ToListAsync();
        }

        // اجرای Stored Procedure بدون بازگشت داده (INSERT, UPDATE, DELETE)
        public virtual async Task<int> ExecuteStoredProcedureNonQueryAsync(string procedureName, params SqlParameter[] parameters)
        {
            var sql = BuildStoredProcedureCall(procedureName, parameters);
            return await _context.Database.ExecuteSqlCommandAsync(sql, parameters);
        }

        // اجرای Stored Procedure که یک مقدار واحد برمی‌گردونه
        public virtual async Task<object> ExecuteStoredProcedureScalarAsync(string procedureName, params SqlParameter[] parameters)
        {
            using (var command = _context.Database.Connection.CreateCommand())
            {
                command.CommandText = procedureName;
                command.CommandType = CommandType.StoredProcedure;

                if (parameters != null)
                {
                    command.Parameters.AddRange(parameters);
                }

                if (_context.Database.Connection.State != ConnectionState.Open)
                {
                    await _context.Database.Connection.OpenAsync();
                }

                return await command.ExecuteScalarAsync();
            }
        }

        // اجرای Raw SQL Query
        public virtual async Task<IEnumerable<T>> ExecuteRawSqlAsync(string sql, params object[] parameters)
        {
            return await _context.Database.SqlQuery<T>(sql, parameters).ToListAsync();
        }

        public virtual async Task<IEnumerable<TResult>> ExecuteRawSqlAsync<TResult>(string sql, params object[] parameters) where TResult : class
        {
            return await _context.Database.SqlQuery<TResult>(sql, parameters).ToListAsync();
        }

        private string BuildStoredProcedureCall(string procedureName, SqlParameter[] parameters)
        {
            if (parameters == null || parameters.Length == 0)
            {
                return $"EXEC {procedureName}";
            }

            var paramNames = string.Join(", ", parameters.Select(p => p.ParameterName));
            return $"EXEC {procedureName} {paramNames}";
        }

       
    }
}
