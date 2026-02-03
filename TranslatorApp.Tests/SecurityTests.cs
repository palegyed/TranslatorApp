using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using Newtonsoft.Json;
using Xunit.Abstractions;

namespace TranslatorApp.Tests.Integration
{
	public class SecurityTests : IClassFixture<CustomWebApplicationFactory<Program>>
	{
		private readonly HttpClient _client;
		private readonly ITestOutputHelper _output;

		public SecurityTests(CustomWebApplicationFactory<Program> factory, ITestOutputHelper output)
		{
			_client = factory.CreateClient();
			_output = output;
		}

		private async Task RegisterAsync(string email, string password)
		{
			var registerData = new { Email = email, Password = password };
			var content = new StringContent(JsonConvert.SerializeObject(registerData), Encoding.UTF8, "application/json");
			var response = await _client.PostAsync("/api/auth/register", content);
			response.EnsureSuccessStatusCode();
		}

		private async Task<string> LoginAsync(string email, string password)
		{
			var loginData = new { Email = email, Password = password };
			var content = new StringContent(JsonConvert.SerializeObject(loginData), Encoding.UTF8, "application/json");
			var response = await _client.PostAsync("/api/auth/login", content);

			// If login fails, write the response body for debugging
			if (!response.IsSuccessStatusCode)
			{
				var responseBody = await response.Content.ReadAsStringAsync();
				_output.WriteLine("Login failed: " + responseBody);
				throw new Exception("Login failed");
			}

			var responseBodySuccess = await response.Content.ReadAsStringAsync();
			dynamic loginJson = JsonConvert.DeserializeObject(responseBodySuccess);

			// If the token is not present, throw an error
			if (loginJson.token == null)
			{
				throw new Exception("Token not found in the response");
			}

			return loginJson.token;
		}

		// 1. Autentikációs és autorizációs tesztelés
		[Fact]
		public async Task UnauthorizedUser_ShouldNotAccessAdminEndpoint()
		{
			// Arrange: Login as regular user
			await RegisterAsync("regularuser@example.com", "Password123!");
			var token = await LoginAsync("regularuser@example.com", "Password123!");

			// Act: Try to access admin endpoint
			_client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
			var response = await _client.GetAsync("/api/translate/all");

			// Assert: Expecting 403 Forbidden because regular user should not access admin endpoint
			Assert.Equal(System.Net.HttpStatusCode.Forbidden, response.StatusCode);
		}

		// 2. SQL Injection tesztelés
		[Fact]
		public async Task SqlInjection_ShouldReturnBadRequest_WhenInjectionAttempted()
		{
			var maliciousInput = new { Email = "' OR 1=1 --", Password = "password" };
			var content = new StringContent(JsonConvert.SerializeObject(maliciousInput), Encoding.UTF8, "application/json");

			var response = await _client.PostAsync("/api/auth/login", content);

			// Assert: Expecting a failure response (either bad request or forbidden)
			Assert.False(response.IsSuccessStatusCode);
		}

		// 3. XSS (Cross-Site Scripting) tesztelés
		[Fact]
		public async Task XssInjection_ShouldNotExecuteScript()
		{
			var maliciousInput = new
			{
				TranslationId = 1,
				TranslatorName = "ChatGpt",
				Rating = 5,
				Comment = "<script>alert('XSS')</script>"
			};
			var content = new StringContent(JsonConvert.SerializeObject(maliciousInput), Encoding.UTF8, "application/json");

			var response = await _client.PostAsync("/api/evaluation/evaluate", content);
			var responseBody = await response.Content.ReadAsStringAsync();

			// Assert: Expecting the script to be neutralized
			Assert.DoesNotContain("<script>", responseBody);  // Ensure that the script tag is neutralized
		}

		// 4. HTTPS és Secure Cookie tesztelése
		[Fact]
		public async Task ShouldUseHttpsForSensitiveData()
		{
			var loginData = new { Email = "test@example.com", Password = "Test123!" };
			var content = new StringContent(JsonConvert.SerializeObject(loginData), Encoding.UTF8, "application/json");

			// Simulate sending over HTTPS
			var response = await _client.PostAsync("https://localhost/api/auth/login", content);

			// Assert: Expecting HTTPS response
			Assert.Equal(System.Net.HttpStatusCode.OK, response.StatusCode);
		}

		// 5. JWT Token és Session Management tesztelés
		[Fact]
		public async Task InvalidToken_ShouldReturnUnauthorized_WhenTokenIsInvalid()
		{
			// Arrange: Set up a valid but expired or invalid token
			var invalidToken = "invalid.jwt.token";
			_client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", invalidToken);

			// Act: Try to access a protected resource
			var response = await _client.GetAsync("/api/translate/history");

			// Assert: Expecting HTTP 401 Unauthorized
			Assert.Equal(System.Net.HttpStatusCode.Unauthorized, response.StatusCode);
		}
	}
}