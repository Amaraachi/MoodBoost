using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MoodBoost.API.Data;
using MoodBoost.API.Models;

namespace MoodBoost.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MoodsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public MoodsController(AppDbContext context)
        {
            _context = context;
        }

        // ✅ Get all moods
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Mood>>> GetMoods()
        {
            var moods = await _context.Moods.ToListAsync();
            return Ok(moods);
        }

        // ✅ Get a single mood with its quotes
        [HttpGet("{id}")]
        public async Task<ActionResult<Mood>> GetMood(int id)
        {
            var mood = await _context.Moods
                .Include(m => m.Quotes)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (mood == null)
                return NotFound();

            return mood;
        }
    }
}
