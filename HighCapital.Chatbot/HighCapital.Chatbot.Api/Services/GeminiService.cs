using System.Net.Http;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Configuration;

namespace HighCapital.Chatbot.Api.Services
{
    public class GeminiService
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;

        public GeminiService(IConfiguration configuration)
        {
            _httpClient = new HttpClient();
            _apiKey = configuration["Gemini:ApiKey"] ?? throw new Exception("Chave da API Gemini não configurada.");
        }

        public async Task<string> EnviarPerguntaAsync(string pergunta, string contexto = "")
        {
            // Modelo atualizado (rápido e recente)
            string model = "gemini-2.0-flash";
            string url = $"https://generativelanguage.googleapis.com/v1beta/models/{model}:generateContent?key={_apiKey}";

            // Corpo da requisição
            var requestBody = new
            {
                contents = new object[]
                {
                    new {
                        parts = new object[]
                        {
                            new { text = string.IsNullOrEmpty(contexto) ? pergunta : $"{contexto}\n\nUsuário: {pergunta}" }
                        }
                    }
                }
            };

            var requestJson = JsonSerializer.Serialize(requestBody);

            int maxTentativas = 3;
            int delayMs = 2000;

            for (int tentativa = 1; tentativa <= maxTentativas; tentativa++)
            {
                try
                {
                    var request = new HttpRequestMessage(HttpMethod.Post, url);
                    request.Content = new StringContent(requestJson, Encoding.UTF8, "application/json");

                    var response = await _httpClient.SendAsync(request);

                    if (response.StatusCode == System.Net.HttpStatusCode.TooManyRequests)
                    {
                        if (tentativa == maxTentativas)
                            throw new Exception("Erro na API Gemini: TooManyRequests após várias tentativas.");

                        await Task.Delay(delayMs);
                        delayMs *= 2;
                        continue;
                    }

                    if (!response.IsSuccessStatusCode)
                        throw new Exception($"Erro na API Gemini: {response.StatusCode}");

                    var jsonResponse = await response.Content.ReadAsStringAsync();
                    using var document = JsonDocument.Parse(jsonResponse);

                    // Pega a resposta do Gemini
                    var resposta = document.RootElement
                        .GetProperty("candidates")[0]
                        .GetProperty("content")
                        .GetProperty("parts")[0]
                        .GetProperty("text")
                        .GetString();

                    return resposta ?? "Não foi possível obter resposta do Gemini.";
                }
                catch (Exception ex)
                {
                    if (tentativa == maxTentativas)
                        return $"Erro ao consultar a API do Gemini: {ex.Message}";
                }
            }

            return "Erro ao consultar a API do Gemini após várias tentativas.";
        }
    }
}
