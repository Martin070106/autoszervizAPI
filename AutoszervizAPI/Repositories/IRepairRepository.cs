using System.Collections.Generic;
using AutoSzervizAPI.Models;

namespace AutoSzervizAPI.Repositories
{
    public interface IRepairRepository
    {
        IEnumerable<Repair> GetAllRepairs();
        Repair? GetRepairById(int id);
        int CreateRepair(Repair repair);
        bool DeleteRepair(int id);

        // For complex query
        IEnumerable<dynamic> GetRepairsWithCarAndCustomer();
    }
}
