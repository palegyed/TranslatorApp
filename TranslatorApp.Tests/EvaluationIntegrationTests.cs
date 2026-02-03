using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using Newtonsoft.Json;
using Xunit.Abstractions;

namespace TranslatorApp.Tests.Integration
{
    public class EvaluationIntegrationTests : IClassFixture<CustomWebApplicationFactory<Program>>
    {
        private readonly HttpClient _client;
        private readonly ITestOutputHelper _output;

        public EvaluationIntegrationTests(CustomWebApplicationFactory<Program> factory, ITestOutputHelper output)
        {
            _client = factory.CreateClient();
            _output = output;
        }

        private async Task<string> LoginAsync(string email, string password)
        {
            var loginData = new { Email = email, Password = password };
            var content = new StringContent(JsonConvert.SerializeObject(loginData), Encoding.UTF8, "application/json");
            var response = await _client.PostAsync("/api/auth/login", content);
            response.EnsureSuccessStatusCode();
            var responseBody = await response.Content.ReadAsStringAsync();
            dynamic loginJson = JsonConvert.DeserializeObject(responseBody)!;
            if(loginJson?.token == null)
            {
                throw new Exception("Token is null or missing from login response.");
            }
            return loginJson.token;
        }

        [Fact]
        public async Task EvaluateTranslation_ShouldReturnOk_WhenValidRequest()
        {
            // Use LoginAsync to get the token
            var token = await LoginAsync("test@example.com", "Test123!");

            // Act: Translate text
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            var translationRequest = new
            {
                Text = "Hello world!",
                SourceLanguage = "en",
                TargetLanguage = "hu"
            };

            var requestContent = new StringContent(JsonConvert.SerializeObject(translationRequest), Encoding.UTF8, "application/json");
            var response = await _client.PostAsync("/api/translate/translate", requestContent);
            var responseBody = await response.Content.ReadAsStringAsync();
            dynamic translationJson = JsonConvert.DeserializeObject(responseBody)!;
            if(translationJson?.id == null)
            {
                throw new Exception("Translation ID is null or missing from translation response.");
            }
            int translationId = translationJson.id;

            // Assert: Check if translation is correct
            response.EnsureSuccessStatusCode();
            Assert.Contains("Hello world!", responseBody);  // Check if the translation is correct
            Assert.Contains("hu", responseBody);  // Check if the target language is correct

            // Act: Call Evaluate endpoint with a valid request
            var request = new
            {
                TranslationId = translationId,
                Rating = 5,
                Comment = "Great translation!",
                TranslatorName = "ChatGpt"
            };
            requestContent = new StringContent(JsonConvert.SerializeObject(request), Encoding.UTF8, "application/json");
            response = await _client.PostAsync("/api/evaluation/evaluate", requestContent);
            responseBody = await response.Content.ReadAsStringAsync();

            dynamic evaluationJson = JsonConvert.DeserializeObject(responseBody)!;
            if(evaluationJson?.id == null)
            {
                throw new Exception("Evaluation ID is null or missing from evaluation response.");
            }
            int evaluationId = evaluationJson.id;

            _output.WriteLine(">>> Evaluation response: " + responseBody);

            // Assert: Expecting HTTP 200 OK
            Assert.True(response.IsSuccessStatusCode);
            Assert.Contains("Great translation!", responseBody);  // Ensure comments are returned
            Assert.Contains("ChatGpt", responseBody);

            await _client.DeleteAsync($"/api/evaluation/{evaluationId}");
            await _client.DeleteAsync($"/api/translate/{translationId}");
        }

        [Fact]
        public async Task UpdateEvaluation_ShouldReturnOk_WhenValidRequest()
        {
            // Use LoginAsync to get the token
            var token = await LoginAsync("test@example.com", "Test123!");

            // Act: Translate text
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            var translationRequest = new
            {
                Text = "Hello world!",
                SourceLanguage = "en",
                TargetLanguage = "hu"
            };

            var requestContent = new StringContent(JsonConvert.SerializeObject(translationRequest), Encoding.UTF8, "application/json");
            var response = await _client.PostAsync("/api/translate/translate", requestContent);
            var responseBody = await response.Content.ReadAsStringAsync();
            dynamic translationJson = JsonConvert.DeserializeObject(responseBody)!;
            if(translationJson?.id == null)
            {
                throw new Exception("Translation ID is null or missing from translation response.");
            }
            int translationId = translationJson.id;

            // Assert: Check if translation is correct
            response.EnsureSuccessStatusCode();
            Assert.Contains("Hello world!", responseBody);  // Check if the translation is correct
            Assert.Contains("hu", responseBody);  // Check if the target language is correct

            // Act: Call Evaluate endpoint with a valid request
            var request = new
            {
                TranslationId = translationId,
                Rating = 5,
                Comment = "Great translation!",
                TranslatorName = "ChatGpt"
            };
            requestContent = new StringContent(JsonConvert.SerializeObject(request), Encoding.UTF8, "application/json");
            response = await _client.PostAsync("/api/evaluation/evaluate", requestContent);
            responseBody = await response.Content.ReadAsStringAsync();

            _output.WriteLine(">>> Evaluation response: " + responseBody);

            // Assert: Expecting HTTP 200 OK
            Assert.True(response.IsSuccessStatusCode);
            Assert.Contains("Great translation!", responseBody);
            Assert.Contains("ChatGpt", responseBody);

            dynamic createdEval = JsonConvert.DeserializeObject(responseBody)!;
            int evalId = createdEval.id;

            // Act: Call Update endpoint with a valid request
            var updateRequest = new
            {
                TranslationId = translationId,
                Rating = 4,
                Comment = "Updated comment!",
                TranslatorName = "ChatGpt"
            };
            var updateContent = new StringContent(JsonConvert.SerializeObject(updateRequest), Encoding.UTF8, "application/json");
            response = await _client.PutAsync($"/api/evaluation/{evalId}", updateContent);
            responseBody = await response.Content.ReadAsStringAsync();

            _output.WriteLine(">>> Update evaluation response: " + responseBody);

            // Assert: Expecting HTTP 200 OK
            Assert.True(response.IsSuccessStatusCode);
            Assert.Contains("Updated comment!", responseBody);  // Ensure updated comments are returned
            Assert.Contains("ChatGpt", responseBody);

            // Delete User translation and evaluation
            await _client.DeleteAsync($"/api/evaluation/{evalId}");
            var historyResponse = await _client.GetAsync("/api/translate/history");
            var historyBody = await historyResponse.Content.ReadAsStringAsync();
            _output.WriteLine(">>> History Body: " + historyBody);

            await _client.DeleteAsync($"/api/translate/{translationId}");
        }

        [Fact]
        public async Task DeleteEvaluation_ShouldReturnNoContent_WhenValidRequest()
        {
            // Use LoginAsync to get the token
            var token = await LoginAsync("test@example.com", "Test123!");

            // Act: Translate text
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            var translationRequest = new
            {
                Text = "Hello world!",
                SourceLanguage = "en",
                TargetLanguage = "hu"
            };

            var requestContent = new StringContent(JsonConvert.SerializeObject(translationRequest), Encoding.UTF8, "application/json");
            var response = await _client.PostAsync("/api/translate/translate", requestContent);
            var responseBody = await response.Content.ReadAsStringAsync();
            dynamic translationJson = JsonConvert.DeserializeObject(responseBody)!;
            if(translationJson?.id == null)
            {
                throw new Exception("Translation ID is null or missing from translation response.");
            }
            int translationId = translationJson.id;

            // Assert: Check if translation is correct
            response.EnsureSuccessStatusCode();
            Assert.Contains("Hello world!", responseBody);  // Check if the translation is correct
            Assert.Contains("hu", responseBody);  // Check if the target language is correct

            // Act: Call Evaluate endpoint with a valid request
            var request = new
            {
                TranslationId = translationId,
                Rating = 5,
                Comment = "Great translation!",
                TranslatorName = "DeepL"
            };
            requestContent = new StringContent(JsonConvert.SerializeObject(request), Encoding.UTF8, "application/json");
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            response = await _client.PostAsync("/api/evaluation/evaluate", requestContent);
            responseBody = await response.Content.ReadAsStringAsync();

            _output.WriteLine(">>> Evaluation response: " + responseBody);

            // Assert: Expecting HTTP 200 OK
            Assert.True(response.IsSuccessStatusCode);
            Assert.Contains("Great translation!", responseBody);
            Assert.Contains("DeepL", responseBody);

            // Act: Get the ID of the created evaluation for deletion
            dynamic evaluationJson = JsonConvert.DeserializeObject(responseBody)!;
            if(evaluationJson?.id == null)
            {
                throw new Exception("Evaluation ID is null or missing from evaluation response.");
            }
            int evaluationId = evaluationJson.id; // Get the ID dynamically from the response

            // Act: Call Delete endpoint for evaluation with dynamic ID
            var deleteResponse = await _client.DeleteAsync($"/api/evaluation/{evaluationId}");
            var deleteResponseBody = await deleteResponse.Content.ReadAsStringAsync();

            _output.WriteLine(">>> Delete evaluation response: " + deleteResponseBody);

            // Assert: Expecting HTTP 204 No Content
            Assert.Equal(System.Net.HttpStatusCode.NoContent, deleteResponse.StatusCode);
            await _client.DeleteAsync($"/api/translate/{translationId}");
        }

        [Fact]
        public async Task GetMyEvaluations_ShouldReturnOk_WhenEvaluationsExist()
        {
            // Use LoginAsync to get the token
            var token = await LoginAsync("test@example.com", "Test123!");

            // Act: Translate text
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            var translationRequest = new
            {
                Text = "Hello world!",
                SourceLanguage = "en",
                TargetLanguage = "hu"
            };

            var requestContent = new StringContent(JsonConvert.SerializeObject(translationRequest), Encoding.UTF8, "application/json");
            var response = await _client.PostAsync("/api/translate/translate", requestContent);
            var responseBody = await response.Content.ReadAsStringAsync();
            dynamic translationJson = JsonConvert.DeserializeObject(responseBody)!;
            if(translationJson?.id == null)
            {
                throw new Exception("Translation ID is null or missing from translation response.");
            }
            int translationId = translationJson.id;

            // Assert: Check if translation is correct
            response.EnsureSuccessStatusCode();
            Assert.Contains("Hello world!", responseBody);  // Check if the translation is correct
            Assert.Contains("hu", responseBody);  // Check if the target language is correct

            // Act: Call Evaluate endpoint with a valid request
            var request = new
            {
                TranslationId = 1,
                Rating = 5,
                Comment = "Great translation!",
                TranslatorName = "Microsoft Translator"
            };
            requestContent = new StringContent(JsonConvert.SerializeObject(request), Encoding.UTF8, "application/json");
            response = await _client.PostAsync("/api/evaluation/evaluate", requestContent);
            responseBody = await response.Content.ReadAsStringAsync();

            dynamic evaluationJson = JsonConvert.DeserializeObject(responseBody)!;
            if(evaluationJson?.id == null)
            {
                throw new Exception("Evaluation ID is null or missing from evaluation response.");
            }
            int evaluationId = evaluationJson.id;


            _output.WriteLine(">>> Evaluation response: " + responseBody);

            // Assert: Expecting HTTP 200 OK
            Assert.True(response.IsSuccessStatusCode);
            Assert.Contains("Great translation!", responseBody);
            Assert.Contains("Microsoft Translator", responseBody);

            response = await _client.GetAsync("/api/evaluation/mine");
            responseBody = await response.Content.ReadAsStringAsync();

            _output.WriteLine(">>> Get My Evaluations response: " + responseBody);

            // Assert: Expecting HTTP 200 OK
            Assert.True(response.IsSuccessStatusCode);
            Assert.Contains("Great translation!", responseBody);
            Assert.Contains("Microsoft Translator", responseBody);  // Ensure there's some evaluation data

            await _client.DeleteAsync($"/api/evaluation/{evaluationId}");
            await _client.DeleteAsync($"/api/translate/{translationId}");
        }
    }
}