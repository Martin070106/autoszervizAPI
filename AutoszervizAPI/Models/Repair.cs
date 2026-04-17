using System;

namespace AutoSzervizAPI.Models
{
    public class Repair
    {
        public int Id { get; set; }
        public DateTime RepairDate { get; set; }
        public string? Description { get; set; }
        public decimal Cost { get; set; }
        public int CarId { get; set; }
    }
}
