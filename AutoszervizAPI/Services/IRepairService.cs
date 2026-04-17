using System.Collections.Generic;
using AutoSzervizAPI.Models;

namespace AutoSzervizAPI.Services
{
    public interface IRepairService
    {
        IEnumerable<Repair> GetAllRepairs();
        Repair? GetRepairById(int id);
        int CreateRepair(Repair repair);
        bool DeleteRepair(int id);
        IEnumerable<dynamic> GetRepairsWithCarAndCustomer();
    }
}
