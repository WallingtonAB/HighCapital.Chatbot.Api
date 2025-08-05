using HighCapital.Chatbot.Api.Models;
using HighCapital.Chatbot.Api.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HighCapital.Chatbot.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BotController : ControllerBase
    {
        private readonly AppDbContext _context;

        public BotController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Bot
        // Retorna bots com mensagens incluídas (histórico)
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Bot>>> GetBots()
        {
            return await _context.Bots
                .Include(b => b.Mensagens)
                .ToListAsync();
        }

        // GET: api/Bot/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Bot>> GetBot(int id)
        {
            var bot = await _context.Bots
                .Include(b => b.Mensagens)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (bot == null)
            {
                return NotFound();
            }

            return bot;
        }

        // POST: api/Bot
        [HttpPost]
        public async Task<ActionResult<Bot>> PostBot(Bot bot)
        {
            _context.Bots.Add(bot);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetBot), new { id = bot.Id }, bot);
        }

        // PUT: api/Bot/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutBot(int id, Bot bot)
        {
            if (id != bot.Id)
                return BadRequest();

            var existingBot = await _context.Bots.FindAsync(id);
            if (existingBot == null)
                return NotFound();

            // Atualiza somente os campos permitidos (evitando problemas de ciclo e tracking)
            existingBot.Nome = bot.Nome;
            existingBot.Contexto = bot.Contexto;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!BotExists(id))
                    return NotFound();
                else
                    throw;
            }

            return Ok(existingBot);
        }
        

        // DELETE: api/Bot/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBot(int id)
        {
            var bot = await _context.Bots
                .Include(b => b.Mensagens)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (bot == null)
            {
                return NotFound();
            }

            // Remove mensagens relacionadas
            _context.Mensagens.RemoveRange(bot.Mensagens);

            // Remove o bot
            _context.Bots.Remove(bot);

            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool BotExists(int id)
        {
            return _context.Bots.Any(e => e.Id == id);
        }
    }
}
