using InventoryApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryApp.Repositories
{
    public interface IIndividualRepository : IRepository<Individual>
    {
        Task<IEnumerable<Individual>> GetActiveIndividualsAsync();
        Task<Individual> GetByNationalCodeAsync(string nationalCode);
        Task<IEnumerable<Individual>> SearchByNameAsync(string name);
        Task<IEnumerable<Individual>> GetFrequentVisitorsAsync(int minVisits = 5);
        Task<bool> ExistsByNationalCodeAsync(string nationalCode);
    }
}
