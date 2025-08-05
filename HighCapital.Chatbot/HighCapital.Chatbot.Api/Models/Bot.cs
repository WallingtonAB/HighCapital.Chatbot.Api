namespace HighCapital.Chatbot.Api.Models
{
    public class Bot
    {
        public int Id { get; set; }
        public string Nome { get; set; } = "";
        public string Contexto { get; set; } = "";

        // Relação 1:N (um Bot pode ter várias mensagens)
        public List<Mensagem> Mensagens { get; set; } = new List<Mensagem>();
    }
}
