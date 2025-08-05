using System.Text.Json.Serialization;

namespace HighCapital.Chatbot.Api.Models
{
    public class Mensagem
    {
        public int Id { get; set; }
        public string TextoUsuario { get; set; } = "";
        public string TextoBot { get; set; } = "";
        public DateTime DataHora { get; set; } = DateTime.Now;

        // Relação com o Bot
        public int BotId { get; set; }

        [JsonIgnore]
        public Bot? Bot { get; set; }
    }
}
