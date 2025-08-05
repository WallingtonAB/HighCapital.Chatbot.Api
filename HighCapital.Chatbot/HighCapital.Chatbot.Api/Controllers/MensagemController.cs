using HighCapital.Chatbot.Api.Models;
using HighCapital.Chatbot.Api.Data;
using HighCapital.Chatbot.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HighCapital.Chatbot.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MensagemController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly GeminiService _geminiService;

        public MensagemController(AppDbContext context, GeminiService geminiService)
        {
            _context = context;
            _geminiService = geminiService;
        }

        // POST: api/Mensagem
        [HttpPost]
        public async Task<ActionResult<Mensagem>> PostMensagem([FromBody] Mensagem mensagem)
        {
            var bot = await _context.Bots.FindAsync(mensagem.BotId);
            if (bot == null)
                return NotFound(new { message = "Bot não encontrado." });

            var resposta = await _geminiService.EnviarPerguntaAsync(mensagem.TextoUsuario, bot.Contexto);

            mensagem.TextoBot = resposta;
            mensagem.DataHora = DateTime.Now;

            _context.Mensagens.Add(mensagem);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetMensagem), new { id = mensagem.Id }, mensagem);
        }

        // GET: api/Mensagem/bot/1  (lista mensagens do bot 1 - histórico)
        [HttpGet("bot/{botId}")]
        public async Task<ActionResult<IEnumerable<Mensagem>>> GetMensagensPorBot(int botId)
        {
            var botExists = await _context.Bots.AnyAsync(b => b.Id == botId);
            if (!botExists)
                return NotFound(new { message = "Bot não encontrado." });

            var mensagens = await _context.Mensagens
                .Where(m => m.BotId == botId)
                .OrderBy(m => m.DataHora)
                .ToListAsync();

            return mensagens;
        }

        // GET: api/Mensagem/5 (mensagem específica)
        [HttpGet("{id}")]
        public async Task<ActionResult<Mensagem>> GetMensagem(int id)
        {
            var mensagem = await _context.Mensagens.FindAsync(id);
            if (mensagem == null)
                return NotFound();

            return mensagem;
        }

        // PUT: api/Mensagem/5 (editar mensagem)
        [HttpPut("{id}")]
        public async Task<IActionResult> PutMensagem(int id, Mensagem mensagem)
        {
            if (id != mensagem.Id)
                return BadRequest();

            _context.Entry(mensagem).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!MensagemExists(id))
                    return NotFound();
                else
                    throw;
            }

            return NoContent();
        }

        // DELETE: api/Mensagem/5 (apagar mensagem)
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMensagem(int id)
        {
            var mensagem = await _context.Mensagens.FindAsync(id);
            if (mensagem == null)
                return NotFound();

            _context.Mensagens.Remove(mensagem);
            await _context.SaveChangesAsync();

            return NoContent();
        }
        [HttpDelete("limpar-tudo")]
        public async Task<IActionResult> LimparMensagens()
        {
            var mensagens = _context.Mensagens;
            _context.Mensagens.RemoveRange(mensagens);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Todas as mensagens foram deletadas." });
        }

        private bool MensagemExists(int id)
        {
            return _context.Mensagens.Any(e => e.Id == id);
        }
    }

}
