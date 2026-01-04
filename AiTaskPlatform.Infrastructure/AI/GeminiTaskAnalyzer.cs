using AiTaskPlatform.Application.Interfaces;
using AiTaskPlatform.Domain.Enums;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Net.Http.Json;
using System.Text.Json;
using DomainTask = AiTaskPlatform.Domain.Entities.Task;

namespace AiTaskPlatform.Infrastructure.AI
{
    public class GeminiTaskAnalyzer : IAiTaskAnalyzer
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;
        private readonly string _model; // Konfigurálható modell
        private readonly ILogger<GeminiTaskAnalyzer> _logger;

        public GeminiTaskAnalyzer(HttpClient httpClient, IConfiguration config, ILogger<GeminiTaskAnalyzer> logger)
        {
            _httpClient = httpClient;
            _apiKey = config["Gemini:ApiKey"];
            _model = config["Gemini:Model"] ?? "gemini-1.5-flash";
            _logger = logger;
        }

        public async Task<AiAnalysisResult> AnalyzeAsync(DomainTask task, CancellationToken ct)
        {
            int maxRetries = 3;
            int attempt = 0;

            while (attempt < maxRetries)
            {
                attempt++;
                try
                {
                    var result = await TryGeminiAsync(task);
                    if (result != null) return result;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, $"Gemini API hiba (Próbálkozás: {attempt}).");
                }

                var delay = TimeSpan.FromSeconds(Math.Pow(2, attempt));
                _logger.LogWarning($"Várakozás {delay.TotalSeconds} másodpercig az újrapróbálkozás előtt...");
                await System.Threading.Tasks.Task.Delay(delay);
            }

            _logger.LogWarning("Gemini elemzés sikertelen, fallback érték használata.");
            return new AiAnalysisResult(50, RiskLevel.Medium);
        }

        private async Task<AiAnalysisResult?> TryGeminiAsync(DomainTask task)
        {
            var timeout = TimeSpan.FromSeconds(30);
            using var cts = new CancellationTokenSource(timeout);

            var url = $"https://generativelanguage.googleapis.com/v1beta/models/{_model}:generateContent?key={_apiKey}";

            using var req = new HttpRequestMessage(HttpMethod.Post, url);

            string prompt = $@"
                Te egy senior projektmenedzser vagy. Elemezd az alábbi feladatot!
                Cím: {task.Title}
                Leírás: {task.Description}
                Határidő: {task.DeadLine}

                Feladat:
                1. Becsüld meg a prioritást 0-100 között (priorityScore).
                2. Becsüld meg a kockázatot (riskLevel): Low, Medium, High vagy Critical.

                KIZÁRÓLAG JSON formátumban válaszolj, magyarázat nélkül!
                
                Kimenet formátum:
                {{
                    ""priorityScore"": <0-100>,
                    ""riskLevel"": ""Medium""
                }}
            ";

            var payload = new
            {
                contents = new[]
            {
              new { parts = new[] { new { text = prompt } } }
            },
                generationConfig = new
                {
                    temperature = 0.4,
                    responseMimeType = "application/json" 
                }
            };

            req.Content = JsonContent.Create(payload);

            HttpResponseMessage res;
            try
            {
                res = await _httpClient.SendAsync(req, cts.Token);
                res.EnsureSuccessStatusCode();
            }
            catch (Exception ex)
            {
                _logger.LogError($"HTTP hiba: {ex.Message}");
                return null;
            }

            var json = await res.Content.ReadAsStringAsync(cts.Token);

            try
            {
                var doc = JsonDocument.Parse(json);

                if (!doc.RootElement.TryGetProperty("candidates", out var candidates)) return null;

                var text = candidates[0]
                    .GetProperty("content")
                    .GetProperty("parts")[0]
                    .GetProperty("text")
                    .GetString() ?? "";

                var cleanJson = ExtractJson(text);

                var resultDto = JsonSerializer.Deserialize<AiResultDto>(cleanJson, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                if (resultDto == null) return null;

                // Enum konverzió
                if (!Enum.TryParse(resultDto.RiskLevel, true, out RiskLevel riskEnum))
                {
                    riskEnum = RiskLevel.Medium;
                }

                return new AiAnalysisResult(resultDto.PriorityScore, riskEnum);
            }
            catch (Exception ex)
            {
                _logger.LogError($"JSON parse hiba: {ex.Message}");
                return null;
            }
        }

        private string ExtractJson(string text)
        {
            var start = text.IndexOf("{");
            var end = text.LastIndexOf("}");

            if (start >= 0 && end > start)
            {
                return text.Substring(start, end - start + 1);
            }
            return text; 
        }

        private class AiResultDto
        {
            public int PriorityScore { get; set; }
            public string RiskLevel { get; set; }
        }
    }
}