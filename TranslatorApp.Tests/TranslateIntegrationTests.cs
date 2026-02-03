using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using Newtonsoft.Json;
using Xunit.Abstractions;

namespace TranslatorApp.Tests.Integration
{
    public class TranslateIntegrationTests : IClassFixture<CustomWebApplicationFactory<Program>>
    {
        private readonly HttpClient _client;
        private readonly ITestOutputHelper _output;

        public TranslateIntegrationTests(CustomWebApplicationFactory<Program> factory, ITestOutputHelper output)
        {
            _client = factory.CreateClient();
            _output = output;
        }

        private async Task RegisterAsync(string email, string password)
        {
            var content = new StringContent(
                JsonConvert.SerializeObject(new { Email = email, Password = password }),
                Encoding.UTF8, "application/json");

            var response = await _client.PostAsync("/api/auth/register", content);
            response.EnsureSuccessStatusCode();
        }

        private async Task<string> LoginAsync(string email, string password)
        {
            var content = new StringContent(
                JsonConvert.SerializeObject(new { Email = email, Password = password }),
                Encoding.UTF8, "application/json");

            var response = await _client.PostAsync("/api/auth/login", content);

            if (!response.IsSuccessStatusCode)
            {
                var errorMessage = await response.Content.ReadAsStringAsync();
                _output.WriteLine($"Login failed with status code {response.StatusCode}: {errorMessage}");
            }

            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();
            dynamic obj = JsonConvert.DeserializeObject(json)!;
            if (obj?.token == null)
            {
                throw new Exception("Token is null or missing from login response.");
            }
            return (string)obj.token;
        }

        private async Task<dynamic> TranslateAsync(string text)
        {
            var request = new
            {
                Text = text,
                SourceLanguage = "en",
                TargetLanguage = "hu"
            };

            var content = new StringContent(JsonConvert.SerializeObject(request), Encoding.UTF8, "application/json");
            var response = await _client.PostAsync("/api/translate/translate", content);
            response.EnsureSuccessStatusCode();

            var responseBody = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject(responseBody)!;
        }

        [Fact]
        public async Task TranslateText_ShouldReturnUnauthorized()
        {
            // Arrange
            var request = new
            {
                Text = "Test translation",
                SourceLanguage = "en",
                TargetLanguage = "hu"
            };

            var requestContent = new StringContent(JsonConvert.SerializeObject(request), Encoding.UTF8, "application/json");

            // Act
            var response = await _client.PostAsync("/api/translate/translate", requestContent);

            // Assert
            Assert.Equal(System.Net.HttpStatusCode.Unauthorized, response.StatusCode);
        }


        [Fact]
        public async Task TranslateText_ShouldReturnTranslation_WhenAuthorized()
        {
            // Arrange: Login and get token using LoginAsync
            string token = await LoginAsync("test@example.com", "Test123!");

            // Act: Translate text using TranslateAsync
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            var translationResponse = await TranslateAsync("Hello world!");

            // Assert: Check if translation is correct
            Assert.Contains("Hello world!", translationResponse.ToString());  // Check if the translation is correct
            Assert.Contains("hu", translationResponse.ToString());  // Check if the target language is correct

            var historyResponse = await _client.GetAsync("/api/translate/history");
            var historyBody = await historyResponse.Content.ReadAsStringAsync();
            _output.WriteLine(">>> History Body: " + historyBody);
            dynamic historyJson = JsonConvert.DeserializeObject(historyBody)!;
            int translationId = historyJson[0].id;

            await _client.DeleteAsync($"/api/translate/{translationId}");
        }

        [Fact]
        public async Task GetTranslationHistory_ReturnsOwnTranslations_ThenDeleteTranslation()
        {
            // Arrange: Login and get token using LoginAsync
            string token = await LoginAsync("test@example.com", "Test123!");

            // Act: Submit a translation and get history
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            var translationResponse = await TranslateAsync("Hello welt!");

            // Assert: Verify that the translation is in the history
            var historyResponse = await _client.GetAsync("/api/translate/history");
            var historyBody = await historyResponse.Content.ReadAsStringAsync();
            _output.WriteLine(">>> History Body: " + historyBody);

            historyResponse.EnsureSuccessStatusCode();
            Assert.Contains("Hello welt!", historyBody);

            dynamic historyJson = JsonConvert.DeserializeObject(historyBody)!;
            int translationId = historyJson[0].id;

            // Act: Delete the translation
            var deleteResponse = await _client.DeleteAsync($"/api/translate/{translationId}");
            Assert.Equal(System.Net.HttpStatusCode.NoContent, deleteResponse.StatusCode);

            // Act: Check if it's deleted by fetching the history again
            var historyAfterDeleteResponse = await _client.GetAsync("/api/translate/history");
            var historyAfterDeleteBody = await historyAfterDeleteResponse.Content.ReadAsStringAsync();

            // Assert: Verify that the translation is no longer in the history
            Assert.DoesNotContain("Hello welt!", historyAfterDeleteBody);  // Check that the translation is no longer in the history
        }

        [Fact]
        public async Task DeleteTranslation_ShouldReturnNotFound_WhenTranslationDoesNotExist()
        {
            // Arrange: Login and get token using LoginAsync
            string token = await LoginAsync("test@example.com", "Test123!");

            // Act: Try to delete a translation with an invalid ID (999)
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            var deleteResponse = await _client.DeleteAsync("/api/translate/999"); // Invalid translation ID

            // Assert: It should return Not Found since the translation does not exist
            Assert.Equal(System.Net.HttpStatusCode.NotFound, deleteResponse.StatusCode);  // Expecting HTTP 404 Not Found
            var deleteResponseBody = await deleteResponse.Content.ReadAsStringAsync();
            Assert.Contains("A fordítás nem található.", deleteResponseBody);  // Check if the error message contains "Translation not found"
        }

        [Fact]
        public async Task AdminCanSeeAllTranslationsFromMultipleUsers()
        {
            // Act: User A translation using LoginAsync and TranslateAsync
            await RegisterAsync("usera@example.com", "UserApass!");
            var userALogin = await LoginAsync("usera@example.com", "UserApass!");
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", userALogin);
            await TranslateAsync("User A text");

            // User B registration and translation using LoginAsync and TranslateAsync
            await RegisterAsync("userb@example.com", "UserBpass!");
            var userBLogin = await LoginAsync("userb@example.com", "UserBpass!");
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", userBLogin);
            await TranslateAsync("User B text");

            // Admin login again to get all translations using LoginAsync
            var adminLogin = await LoginAsync("admin@example.com", "Admin123!");
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", adminLogin);

            // Act: Admin gets all translations
            var translationsResponse  = await _client.GetAsync("/api/translate/all");
            var translationsBody  = await translationsResponse.Content.ReadAsStringAsync();
            _output.WriteLine(">>> Translations response: " + translationsBody);
            //await Task.Delay(2000);

            // Assert: Admin sees both User A and User B's translations
            Assert.Contains("User A text", translationsBody);
            Assert.Contains("User B text", translationsBody);

            // Delete User A's translation using LoginAsync and TranslateAsync
            userALogin = await LoginAsync("usera@example.com", "UserApass!");
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", userALogin);

            var historyResponse = await _client.GetAsync("/api/translate/history");
            var historyBody = await historyResponse.Content.ReadAsStringAsync();
            _output.WriteLine(">>> History Body: " + historyBody);
            dynamic historyJson = JsonConvert.DeserializeObject(historyBody)!;
            int translationId = historyJson[0].id;

            await _client.DeleteAsync($"/api/translate/{translationId}");

            // Delete User B's translation using LoginAsync and TranslateAsync
            userBLogin = await LoginAsync("userb@example.com", "UserBpass!");
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", userBLogin);

            historyResponse = await _client.GetAsync("/api/translate/history");
            historyBody = await historyResponse.Content.ReadAsStringAsync();
            _output.WriteLine(">>> History Body: " + historyBody);
            historyJson = JsonConvert.DeserializeObject(historyBody)!;
            translationId = historyJson[0].id;

            await _client.DeleteAsync($"/api/translate/{translationId}");
        }
    }
}