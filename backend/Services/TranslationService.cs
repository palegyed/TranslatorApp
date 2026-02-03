using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Backend.Models;

namespace Backend.Services
{
    public class TranslationService : ITranslationService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _config;
        private readonly ILogger<TranslationService> _logger;

        public TranslationService(HttpClient httpClient, IConfiguration config, ILogger<TranslationService> logger)
        {
            _httpClient = httpClient;
            _config = config;
            _logger = logger;
        }

        public async Task<string> TranslateWithChatGptAsync(string text, string sourceLang, string targetLang)
        {
            try
            {
                var apiKey = Environment.GetEnvironmentVariable("OPENAI_API_KEY") ?? throw new InvalidOperationException("Missing OPENAI_API_KEY");
                var prompt = $"Translate the following text from {sourceLang} to {targetLang}: {text}";

                _httpClient.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", apiKey);

                var requestBody = new
                {
                    model = "gpt-3.5-turbo",
                    messages = new[]
                    {
                        new { role = "user", content = prompt }
                    }
                };

                var json = JsonSerializer.Serialize(requestBody);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var request = new HttpRequestMessage(HttpMethod.Post, "https://api.openai.com/v1/chat/completions")
                {
                    Content = content
                };
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);

                var response = await _httpClient.SendAsync(request);
                var body = await response.Content.ReadAsStringAsync();
                _logger.LogInformation($"[ChatGPT] Status: {(int)response.StatusCode}, Body: {body}");

                response.EnsureSuccessStatusCode();

                using var doc = JsonDocument.Parse(body);
                return doc.RootElement
                          .GetProperty("choices")[0]
                          .GetProperty("message")
                          .GetProperty("content")
                          .GetString()
                          ?.Trim() ?? "(Hiba: nincs válasz)";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[ChatGPT] Fordítási hiba történt.");
                return "(Hiba a fordítás során)";
            } 
        }

        public async Task<string> TranslateWithGoogleUnofficialAsync(string text, string from, string to)
        {
            try
            {
                var url = $"https://translate.googleapis.com/translate_a/single?client=gtx&sl={from}&tl={to}&dt=t&q={Uri.EscapeDataString(text)}";
                var request = new HttpRequestMessage(HttpMethod.Get, url);
                var response = await _httpClient.SendAsync(request);
                var body = await response.Content.ReadAsStringAsync();
                _logger.LogInformation($"[Google] Status: {(int)response.StatusCode}, Body: {body}");

                var result = JsonSerializer.Deserialize<List<object>>(body);

                if (result?[0] is JsonElement first)
                {
                    var sb = new StringBuilder();
                    foreach (var segment in first.EnumerateArray())
                    {
                        if (segment[0].GetString() is string part)
                        {
                            sb.Append(part);
                        }
                    }
                    return sb.ToString();
                }

                return "(Hiba a fordítás során)";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[GoogleTranslate] Fordítási hiba történt.");
                return "(Hiba a fordítás során)";
            }
        }

        public async Task<string> TranslateWithDeepLAsync(string text, string sourceLang, string targetLang)
        {
            try 
            {
                var apiKey = Environment.GetEnvironmentVariable("DEEPL_API_KEY") ?? throw new InvalidOperationException("Missing DEEPL_API_KEY");

                var endpoint = "https://api-free.deepl.com/v2/translate";

                var request = new HttpRequestMessage(HttpMethod.Post, endpoint)
                {
                    Content = new FormUrlEncodedContent(new Dictionary<string, string>
                    {
                        { "text", text },
                        { "source_lang", sourceLang.ToUpper() },
                        { "target_lang", targetLang.ToUpper() }
                    })
                };
                request.Headers.Authorization = new AuthenticationHeaderValue("DeepL-Auth-Key", apiKey);

                var response = await _httpClient.SendAsync(request);
                var body = await response.Content.ReadAsStringAsync();
                _logger.LogInformation($"[DeepL] Status: {(int)response.StatusCode}, Body: {body}");

                response.EnsureSuccessStatusCode();

                using var json = JsonDocument.Parse(body);
                var translated = json.RootElement
                    .GetProperty("translations")[0]
                    .GetProperty("text")
                    .GetString();

                return translated ?? "(Hiba: nincs válasz)";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[DeepL] Fordítási hiba történt.");
                return "(Hiba a fordítás során)";
            }
        }

        public async Task<string> TranslateWithMicrosoftAsync(string text, string sourceLang, string targetLang)
        {
            try
            {
                var key = Environment.GetEnvironmentVariable("MICROSOFT_TRANSLATOR_KEY") ?? throw new InvalidOperationException("Missing MICROSOFT_TRANSLATOR_KEY");
                var region = Environment.GetEnvironmentVariable("MICROSOFT_TRANSLATOR_REGION") ?? "westeurope";

                var route = $"/translate?api-version=3.0&from={sourceLang}&to={targetLang}";
                var endpoint = "https://api.cognitive.microsofttranslator.com" + route;

                var body = JsonSerializer.Serialize(new[] { new { Text = text } });
                var request = new HttpRequestMessage(HttpMethod.Post, endpoint)
                {
                    Content = new StringContent(body, Encoding.UTF8, "application/json")
                };
                request.Headers.Add("Ocp-Apim-Subscription-Key", key);
                request.Headers.Add("Ocp-Apim-Subscription-Region", region);

                var response = await _httpClient.SendAsync(request);
                var responseBody = await response.Content.ReadAsStringAsync();
                _logger.LogInformation($"[Microsoft Translator] Status: {(int)response.StatusCode}, Body: {responseBody}");

                response.EnsureSuccessStatusCode();

                using var json = JsonDocument.Parse(responseBody);
                return json.RootElement[0].GetProperty("translations")[0].GetProperty("text").GetString() ?? "(Hiba: nincs válasz)";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[MicrosoftTranslator] Fordítási hiba történt.");
                return "(Hiba a fordítás során)";
            }
        }
    }
}
