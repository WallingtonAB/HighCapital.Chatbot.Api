using HighCapital.Chatbot.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace HighCapital.Chatbot.Api.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Bot> Bots { get; set; }
        public DbSet<Mensagem> Mensagens { get; set; }
    }
}
