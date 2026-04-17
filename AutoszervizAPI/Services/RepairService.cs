using System;
using System.Collections.Generic;
using AutoSzervizAPI.Models;
using AutoSzervizAPI.Repositories;

namespace AutoSzervizAPI.Services
{
    public class RepairService : IRepairService
    {
        private readonly IRepairRepository _repo;

        public RepairService(IRepairRepository repo)
        {
            _repo = repo;
        }

        public IEnumerable<Repair> GetAllRepairs() => _repo.GetAllRepairs();

        public Repair? GetRepairById(int id) => _repo.GetRepairById(id);

        public int CreateRepair(Repair repair)
        {
            if (repair.Cost < 0) throw new ArgumentException("Cost cannot be negative");
            if (repair.RepairDate == default) repair.RepairDate = DateTime.UtcNow;
            return _repo.CreateRepair(repair);
        }

        public bool DeleteRepair(int id) => _repo.DeleteRepair(id);

        public IEnumerable<dynamic> GetRepairsWithCarAndCustomer() => _repo.GetRepairsWithCarAndCustomer();
    }
}
