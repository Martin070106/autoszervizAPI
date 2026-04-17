using Microsoft.AspNetCore.Mvc;
using AutoSzervizAPI.Services;
using AutoSzervizAPI.Models;

namespace AutoSzervizAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RepairsController : ControllerBase
    {
        private readonly IRepairService _service;

        public RepairsController(IRepairService service)
        {
            _service = service;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var list = _service.GetAllRepairs();
            return Ok(list);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var item = _service.GetRepairById(id);
            if (item == null) return NotFound();
            return Ok(item);
        }

        [HttpPost]
        public IActionResult Create([FromBody] Repair repair)
        {
            try
            {
                var id = _service.CreateRepair(repair);
                return CreatedAtAction(nameof(GetById), new { id }, new { id });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var ok = _service.DeleteRepair(id);
            if (!ok) return NotFound();
            return NoContent();
        }

        [HttpGet("with-details")]
        public IActionResult GetWithDetails()
        {
            var list = _service.GetRepairsWithCarAndCustomer();
            return Ok(list);
        }
    }
}
