using Laboratory_4.Data;
using Laboratory_4.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Laboratory_4.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class tourController : ControllerBase
    {
        private readonly DbPizzeria _context;
        public tourController(DbPizzeria context) => _context = context;

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Tour>>> GetTours()
        {
            return await _context.Tours
                .Where(t => !t.IsDeleted)
                .ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Tour>> GetTour(Guid id)
        {
            var tour = await _context.Tours.FindAsync(id);
            if (tour == null || tour.IsDeleted)
                return NotFound();

            return tour;
        }

        [HttpPost]
        public async Task<ActionResult<Tour>> CreateTour(Tour tour)
        {
            tour.TourId = Guid.NewGuid();
            _context.Tours.Add(tour);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetTour), new { id = tour.TourId }, tour);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTour(Guid id, Tour tour)
        {
            if (id != tour.TourId)
                return BadRequest();

            _context.Entry(tour).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTour(Guid id)
        {
            var tour = await _context.Tours.FindAsync(id);
            if (tour == null)
                return NotFound();

            tour.IsDeleted = true;
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}