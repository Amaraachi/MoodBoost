using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MoodBoost.API.Data;
using MoodBoost.API.Models;

namespace MoodBoost.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class QuotesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public QuotesController(AppDbContext context)
        {
            _context = context;
        }

        // ✅ Get all quotes
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Quote>>> GetQuotes()
        {
            return await _context.Quotes.ToListAsync();
        }

        // ✅ Get quotes by mood ID (matches JS call)
        [HttpGet("mood/{moodId}")]
        public async Task<ActionResult<IEnumerable<Quote>>> GetQuotesByMood(int moodId)
        {
            var quotes = await _context.Quotes
                .Where(q => q.MoodId == moodId)
                .ToListAsync();

            return Ok(quotes);
        }

        // ✅ Search quotes in a mood by keyword
        [HttpGet("mood/{moodId}/search")]
        public async Task<ActionResult<IEnumerable<Quote>>> SearchQuotes(int moodId, [FromQuery] string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return BadRequest("Keyword is required.");

            var quotes = await _context.Quotes
                .Where(q => q.MoodId == moodId && q.Text.ToLower().Contains(keyword.ToLower()))
                .ToListAsync();

            return Ok(quotes);
        }

        // ✅ Add new quote
        [HttpPost]
        public async Task<ActionResult<Quote>> CreateQuote(Quote quote)
        {
            _context.Quotes.Add(quote);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetQuotes), new { id = quote.Id }, quote);
        }

        // ✅ Edit an existing quote
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateQuote(int id, Quote quote)
        {
            if (id != quote.Id)
                return BadRequest();

            _context.Entry(quote).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // ✅ Delete a quote
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteQuote(int id)
        {
            var quote = await _context.Quotes.FindAsync(id);
            if (quote == null)
                return NotFound();

            _context.Quotes.Remove(quote);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
