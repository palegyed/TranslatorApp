using Backend.Data;
using Backend.Models;
using Backend.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace TranslatorApp.Tests
{
	public class AuthServiceTests
	{
		private AuthService GetAuthService(out AppDbContext context)
		{
			Environment.SetEnvironmentVariable("JWT_SECRET", "1234567890ABCDEF1234567890ABCDEF1234567890ABCDEF1234567890ABCDEF");

			var options = new DbContextOptionsBuilder<AppDbContext>()
				.UseInMemoryDatabase(Guid.NewGuid().ToString())
				.Options;

			context = new AppDbContext(options);

			var configuration = new ConfigurationBuilder().Build();
			return new AuthService(context, configuration);
		}

		[Fact]
		public async Task RegisterAsync_ShouldCreateUser_WhenEmailIsNew()
		{
			// Arrange
			var authService = GetAuthService(out var context);

			// Act
			var user = await authService.RegisterAsync("new@example.com", "SecurePassword123");

			// Assert
			Assert.NotNull(user);
			Assert.Equal("new@example.com", user.Email);
			Assert.True(await context.Users.AnyAsync(u => u.Email == "new@example.com"));
		}

		[Fact]
		public async Task RegisterAsync_ShouldThrowException_WhenEmailAlreadyExists()
		{
			// Arrange
			var authService = GetAuthService(out var context);
			var email = "duplicate@example.com";
			await authService.RegisterAsync(email, "FirstPassword");

			// Act & Assert
			var ex = await Assert.ThrowsAsync<Exception>(() =>
				authService.RegisterAsync(email, "SecondPassword"));

			Assert.Equal("Felhasználó már létezik.", ex.Message);
		}

		[Fact]
		public async Task RegisterAsync_ShouldThrowException_WhenPasswordTooShort()
		{
			var authService = GetAuthService(out _);

			var ex = await Assert.ThrowsAsync<Exception>(() =>
				authService.RegisterAsync("shortpass@example.com", "123"));

			Assert.Equal("A jelszónak legalább 5 karakter hosszúnak kell lennie.", ex.Message);
		}

		[Fact]
		public async Task LoginAsyncWithUser_ShouldReturnToken_WhenCredentialsAreCorrect()
		{
			// Arrange
			var authService = GetAuthService(out var context);
			var email = "user@example.com";
			var password = "StrongPassword123";

			await authService.RegisterAsync(email, password);

			// Act
			var result = await authService.LoginAsyncWithUser(email, password);

			// Assert
			Assert.False(string.IsNullOrWhiteSpace(result.Token));
			Assert.Contains(".", result.Token);
			Assert.NotNull(result.User);
    		Assert.Equal(email, result.User.Email);
		}

		[Fact]
		public async Task LoginAsyncWithUser_ShouldThrowException_WhenPasswordIsIncorrect()
		{
			// Arrange
			var authService = GetAuthService(out var context);
			var email = "wrongpass@example.com";
			var password = "Correct123";
			await authService.RegisterAsync(email, password);

			// Act & Assert
			var ex = await Assert.ThrowsAsync<Exception>(() =>
				authService.LoginAsyncWithUser(email, "IncorrectPassword"));

			Assert.Equal("Hibás jelszó.", ex.Message);
		}

		[Fact]
		public async Task LoginAsyncWithUser_ShouldThrowException_WhenEmailNotFound()
		{
			// Arrange
			var authService = GetAuthService(out var _);
			var email = "notfound@example.com";

			// Act & Assert
			var ex = await Assert.ThrowsAsync<Exception>(() =>
				authService.LoginAsyncWithUser(email, "AnyPassword"));

			Assert.Equal("Hibás bejelentkezés.", ex.Message);
		}

		[Fact]
		public async Task ChangePasswordAsync_ShouldChangePassword_WhenCurrentPasswordIsCorrect()
		{
			// Arrange
			var authService = GetAuthService(out var context);
			var email = "changepass@example.com";
			var oldPassword = "OldPassword123";
			var newPassword = "NewPassword456";

			await authService.RegisterAsync(email, oldPassword);
			var user = await context.Users.FirstAsync();

			// Act
			await authService.ChangePasswordAsync(user.Id, oldPassword, newPassword);

			// Assert
			var result = await authService.LoginAsyncWithUser(email, newPassword);
			Assert.False(string.IsNullOrWhiteSpace(result.Token));
			Assert.Equal(email, result.User.Email);
		}

		[Fact]
		public async Task ChangePasswordAsync_ShouldThrowException_WhenCurrentPasswordIsIncorrect()
		{
			// Arrange
			var authService = GetAuthService(out var context);
			var email = "wrongchangepass@example.com";
			var oldPassword = "CorrectOldPass";
			var wrongPassword = "WrongOldPass";
			var newPassword = "NewPassword123";

			await authService.RegisterAsync(email, oldPassword);
			var user = await context.Users.FirstAsync();

			// Act & Assert
			var ex = await Assert.ThrowsAsync<Exception>(() =>
				authService.ChangePasswordAsync(user.Id, wrongPassword, newPassword));

			Assert.Equal("Hibás jelenlegi jelszó.", ex.Message);
		}

		[Fact]
		public void CreateToken_ShouldContainExpectedClaims()
		{
			// Arrange
			Environment.SetEnvironmentVariable("JWT_SECRET", new string('A', 64));
			var options = new DbContextOptionsBuilder<AppDbContext>()
				.UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
			using var context = new AppDbContext(options);

			var config = new ConfigurationBuilder().Build();
			var service = new AuthService(context, config);

			var user = new User { Id = 1, Email = "test@example.com", Role = "Admin", PasswordHash = new byte[0], PasswordSalt = new byte[0] };

			// Act
			var tokenString = service.CreateToken(user);

			// Assert
			var handler = new JwtSecurityTokenHandler();
			var token = handler.ReadJwtToken(tokenString);
			Assert.Contains(token.Claims, c => c.Type == ClaimTypes.NameIdentifier && c.Value == "1");
			Assert.Contains(token.Claims, c => c.Type == ClaimTypes.Name && c.Value == "test@example.com");
			Assert.Contains(token.Claims, c => c.Type == ClaimTypes.Role && c.Value == "Admin");
		}

		[Fact]
		public void CreateToken_ShouldThrowException_WhenSecretTooShort()
		{
			// Arrange
			Environment.SetEnvironmentVariable("JWT_SECRET", "short");
			var options = new DbContextOptionsBuilder<AppDbContext>()
				.UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
			using var context = new AppDbContext(options);

			var config = new ConfigurationBuilder().Build();
			var service = new AuthService(context, config);

			var user = new User { Id = 1, Email = "test@example.com", Role = "User", PasswordHash = new byte[0], PasswordSalt = new byte[0] };

			// Act & Assert
			var ex = Assert.Throws<ArgumentOutOfRangeException>(() => service.CreateToken(user));
			Assert.Contains("requires a key size", ex.Message, StringComparison.OrdinalIgnoreCase);
		}

	}
}