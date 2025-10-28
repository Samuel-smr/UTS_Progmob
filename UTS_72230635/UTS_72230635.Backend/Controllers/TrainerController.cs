using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UTS_72230635.Backend.Data;
using UTS_72230635.Backend.Model;
using UTS_72230635.Shared.DTO;

namespace UTS_72230635.Backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TrainerController : ControllerBase
    {
        private readonly TrainingDbContext _context;

        public TrainerController(TrainingDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TrainerDto>>> GetAll([FromQuery] string? search)
        {
            var query = _context.Trainers.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
                query = query.Where(t => t.Name.Contains(search) || t.Expertise.Contains(search));

            var trainers = await query
                .Select(t => new TrainerDto
                {
                    TrainerId = t.TrainerId,
                    Name = t.Name,
                    Expertise = t.Expertise,
                    Email = t.Email,
                    Bio = t.Bio
                })
                .ToListAsync();

            return Ok(trainers);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Trainer>> GetById(int id)
        {
            var trainer = await _context.Trainers.FindAsync(id);
            return trainer == null ? NotFound() : Ok(trainer);
        }

        [HttpPost]
        public async Task<ActionResult> Create(Trainer trainer)
        {
            _context.Trainers.Add(trainer);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = trainer.TrainerId }, trainer);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Trainer trainer)
        {
            if (id != trainer.TrainerId) return BadRequest();
            _context.Entry(trainer).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var trainer = await _context.Trainers.FindAsync(id);
            if (trainer == null) return NotFound();
            _context.Trainers.Remove(trainer);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
