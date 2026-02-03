using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using Newtonsoft.Json;
using Xunit.Abstractions;

namespace TranslatorApp.Tests.Integration
{
    public class AuthIntegrationTests : IClassFixture<CustomWebApplicationFactory<Program>>
    {
        private readonly HttpClient _client;
        private readonly ITestOutputHelper _output;

        public AuthIntegrationTests(CustomWebApplicationFactory<Program> factory, ITestOutputHelper output)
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

        [Fact]
        public async Task Register_ShouldReturnBadRequest_WhenEmailIsInvalid()
        {
            // Hibás email
            var registerData = new
            {
                Email = "invalid-email",  // Hibás email formátum
                Password = "ValidPassword123!"
            };

            var registerContent = new StringContent(
                JsonConvert.SerializeObject(registerData),
                Encoding.UTF8,
                "application/json");

            var response = await _client.PostAsync("/api/auth/register", registerContent);
            var responseBody = await response.Content.ReadAsStringAsync();

            _output.WriteLine(">>> Register response with invalid email: " + responseBody);

            // Assert – hibás válasz legyen
            Assert.False(response.IsSuccessStatusCode);  // Várjuk, hogy hibát dobjon
            Assert.Contains("email", responseBody.ToLower());  // Ellenőrizzük, hogy email hibaüzenetet kaptunk
        }

        [Fact]
        public async Task Register_ShouldReturnBadRequest_WhenPasswordIsMissing()
        {
            // Hiányzó jelszó
            var registerData = new
            {
                Email = "valid@example.com",
                Password = ""  // Hiányzó jelszó
            };

            var registerContent = new StringContent(
                JsonConvert.SerializeObject(registerData),
                Encoding.UTF8,
                "application/json");

            var response = await _client.PostAsync("/api/auth/register", registerContent);
            var responseBody = await response.Content.ReadAsStringAsync();

            _output.WriteLine(">>> Register response with missing password: " + responseBody);

            // Assert – hibás válasz legyen
            Assert.False(response.IsSuccessStatusCode);  // Várjuk, hogy hibát dobjon
            Assert.Contains("password", responseBody.ToLower());  // Ellenőrizzük, hogy jelszó hibaüzenetet kaptunk
        }

        [Fact]
        public async Task Register_ShouldReturnBadRequest_WhenWeakPassword()
        {
            // Túl gyenge jelszó
            var registerData = new
            {
                Email = "weakpassword@example.com",
                Password = "123"  // Túl rövid, gyenge jelszó
            };

            var registerContent = new StringContent(
                JsonConvert.SerializeObject(registerData),
                Encoding.UTF8,
                "application/json");

            var response = await _client.PostAsync("/api/auth/register", registerContent);
            var responseBody = await response.Content.ReadAsStringAsync();

            _output.WriteLine(">>> Register response with weak password: " + responseBody);

            // Assert – hibás válasz legyen
            Assert.False(response.IsSuccessStatusCode);  // Várjuk, hogy hibát dobjon
            Assert.Contains("password", responseBody.ToLower());  // Ellenőrizzük, hogy jelszó hibaüzenetet kaptunk
        }

        [Fact]
        public async Task Register_ShouldReturnBadRequest_WhenEmailIsAlreadyTaken()
        {
            // Regisztrálás egy már létező email címmel
            var registerData = new
            {
                Email = "test@example.com",  // Már létező email
                Password = "NewValidPassword123!"
            };

            var registerContent = new StringContent(
                JsonConvert.SerializeObject(registerData),
                Encoding.UTF8,
                "application/json");

            var response = await _client.PostAsync("/api/auth/register", registerContent);
            var responseBody = await response.Content.ReadAsStringAsync();

            _output.WriteLine(">>> Register response with already taken email: " + responseBody);

            // Assert – hibás válasz legyen
            Assert.False(response.IsSuccessStatusCode);
            Assert.Contains("felhasználó már létezik", responseBody.ToLower()); 
        }

        [Fact]
        public async Task Login_ShouldFail_WhenInvalidCredentials()
        {
            // 1. Hibás login adatok
            var loginData = new
            {
                Email = "test@example.com",
                Password = "HibásJelszó123!"
            };

            var loginContent = new StringContent(
                JsonConvert.SerializeObject(loginData),
                Encoding.UTF8,
                "application/json");

            // 2. Kérés
            var response = await _client.PostAsync("/api/auth/login", loginContent);
            var responseBody = await response.Content.ReadAsStringAsync();
            _output.WriteLine(">>> Failed login response: " + responseBody);

            // 3. Assert – hibás válasz legyen
            Assert.False(response.IsSuccessStatusCode);
            Assert.DoesNotContain("token", responseBody.ToLower());
        }

        [Fact]
        public async Task Login_ReturnsToken_WhenValidCredentials()
        {
            // Arrange
            var loginData = new
            {
                Email = "test@example.com",
                Password = "Test123!"
            };

            var content = new StringContent(
                JsonConvert.SerializeObject(loginData),
                Encoding.UTF8,
                "application/json");

            // Act
            var response = await _client.PostAsync("/api/auth/login", content);

            var responseBody = await response.Content.ReadAsStringAsync();
            _output.WriteLine(">>> Login response: " + responseBody); 


            // Assert
            response.EnsureSuccessStatusCode();
            var responseString = await response.Content.ReadAsStringAsync();
            Assert.Contains("token", responseString.ToLower());
        }

        [Fact]
        public async Task ChangePassword_ShouldReturnBadRequest_WhenCurrentPasswordIsIncorrect()
        {
            // Arrange: Hibás régi jelszó
            var loginData = new { Email = "test@example.com", Password = "Test123!" };
            var loginContent = new StringContent(JsonConvert.SerializeObject(loginData), Encoding.UTF8, "application/json");
            var loginResponse = await _client.PostAsync("/api/auth/login", loginContent);
            var loginJson = await loginResponse.Content.ReadAsStringAsync();
            dynamic loginObj = JsonConvert.DeserializeObject(loginJson)!;
            if(loginObj?.token == null)
            {
                throw new Exception("Token is null or missing from login response.");
            }
            string token = loginObj.token;

            // Act: Próba jelszóváltoztatás hibás régi jelszóval
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            var changePasswordRequest = new
            {
                CurrentPassword = "WrongPassword123!",  // Hibás régi jelszó
                NewPassword = "NewValidPassword123!"   // Új jelszó
            };

            var changePasswordContent = new StringContent(JsonConvert.SerializeObject(changePasswordRequest), Encoding.UTF8, "application/json");

            var response = await _client.PostAsync("/api/auth/change-password", changePasswordContent);
            var responseBody = await response.Content.ReadAsStringAsync();
            _output.WriteLine(">>> ChangePassword response with incorrect current password: " + responseBody);

            // Assert: Várjuk, hogy hibás jelszó miatt nem sikerül a változtatás
            Assert.False(response.IsSuccessStatusCode);  // Hibát várunk
            Assert.Contains("hibás jelenlegi jelszó.", responseBody.ToLower());  // A válasz tartalmazza a hibát
        }

        [Fact]
        public async Task ChangePassword_ShouldReturnBadRequest_WhenNewPasswordDoesNotMeetCriteria()
        {
            // Arrange: Hibás új jelszó (például túl gyenge)
            var loginData = new { Email = "test@example.com", Password = "Test123!" };
            var loginContent = new StringContent(JsonConvert.SerializeObject(loginData), Encoding.UTF8, "application/json");
            var loginResponse = await _client.PostAsync("/api/auth/login", loginContent);
            var loginJson = await loginResponse.Content.ReadAsStringAsync();
            dynamic loginObj = JsonConvert.DeserializeObject(loginJson)!;
            if(loginObj?.token == null)
            {
                throw new Exception("Token is null or missing from login response.");
            }
            string token = loginObj.token;

            // Act: Próba jelszóváltoztatás túl gyenge új jelszóval
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            var changePasswordRequest = new
            {
                CurrentPassword = "Test123!",          // Helyes régi jelszó
                NewPassword = "123"                    // Túl gyenge új jelszó
            };

            var changePasswordContent = new StringContent(JsonConvert.SerializeObject(changePasswordRequest), Encoding.UTF8, "application/json");

            var response = await _client.PostAsync("/api/auth/change-password", changePasswordContent);
            var responseBody = await response.Content.ReadAsStringAsync();
            _output.WriteLine(">>> ChangePassword response with weak new password: " + responseBody);

            // Assert: Várjuk, hogy a rendszer a gyenge jelszó miatt visszautasítja a kérést
            Assert.False(response.IsSuccessStatusCode);  // Hibát várunk
        }

        [Fact]
        public async Task ChangePassword_ShouldReturnOk_WhenPasswordIsChangedSuccessfully()
        {
            // 1. Bejelentkezés és token kinyerése
            await RegisterAsync("tobeDeleted@example.com", "ToBeDeleted!");
            var loginData = new { Email = "tobeDeleted@example.com", Password = "ToBeDeleted!" };
            var loginContent = new StringContent(JsonConvert.SerializeObject(loginData), Encoding.UTF8, "application/json");
            var loginResponse = await _client.PostAsync("/api/auth/login", loginContent);
            var loginBody = await loginResponse.Content.ReadAsStringAsync();
            dynamic loginJson = JsonConvert.DeserializeObject(loginBody)!;
            if(loginJson?.token == null)
            {
                throw new Exception("Token is null or missing from login response.");
            }
            string token = loginJson.token;

            // 2. Jelszócsere kérés
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            var changePasswordRequest = new
            {
                CurrentPassword = "ToBeDeleted!",  // régi jelszó
                NewPassword = "NewPassword123!"  // új jelszó
            };

            var changePasswordContent = new StringContent(JsonConvert.SerializeObject(changePasswordRequest), Encoding.UTF8, "application/json");

            // 3. API hívás
            var response = await _client.PostAsync("/api/auth/change-password", changePasswordContent);

            // 4. Assert
            response.EnsureSuccessStatusCode();
            var responseBody = await response.Content.ReadAsStringAsync();
            Assert.Contains("A jelszó sikeresen megváltozott.", responseBody);
        }
    }
}