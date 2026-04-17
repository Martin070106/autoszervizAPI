using System.Collections.Generic;
using System.Data;
using Dapper;
using MySqlConnector;
using AutoSzervizAPI.Models;
using Microsoft.Extensions.Configuration;

namespace AutoSzervizAPI.Repositories
{
    public class RepairRepository : IRepairRepository
    {
        private readonly string _connectionString;

        public RepairRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        private IDbConnection Connection => new MySqlConnection(_connectionString);

        public IEnumerable<Repair> GetAllRepairs()
        {
            using var db = Connection;
            return db.Query<Repair>("SELECT * FROM Repairs");
        }

        public Repair? GetRepairById(int id)
        {
            using var db = Connection;
            return db.QueryFirstOrDefault<Repair>("SELECT * FROM Repairs WHERE Id = @Id", new { Id = id });
        }

        public int CreateRepair(Repair repair)
        {
            using var db = Connection;
            var sql = "INSERT INTO Repairs (RepairDate, Description, Cost, CarId) VALUES (@RepairDate, @Description, @Cost, @CarId); SELECT LAST_INSERT_ID();";
            return db.ExecuteScalar<int>(sql, repair);
        }

        public bool DeleteRepair(int id)
        {
            using var db = Connection;
            var rows = db.Execute("DELETE FROM Repairs WHERE Id = @Id", new { Id = id });
            return rows > 0;
        }

        public IEnumerable<dynamic> GetRepairsWithCarAndCustomer()
        {
            using var db = Connection;
            var sql = @"
SELECT r.RepairDate, r.Description, r.Cost, c.LicensePlate, cust.Name AS CustomerName
FROM Repairs r
JOIN Cars c ON r.CarId = c.Id
JOIN Customers cust ON c.CustomerId = cust.Id
";
            return db.Query(sql);
        }
    }
}
