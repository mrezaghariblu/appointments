using InventoryApp.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryApp.Services
{
    public class ExtendedUnitOfWork : UnitOfWork
    {
        public ExtendedUnitOfWork(Database1Entities context) : base(context)
        {
            
        }

        public new IExtendedRepository<T> GetRepository<T>() where T : class
        {
            var type = typeof(T);

            if (!_repositories.ContainsKey(type))
            {
                _repositories[type] = new ExtendedRepository<T>(_context);
            }

            return (IExtendedRepository<T>)_repositories[type];
        }
    }
}
