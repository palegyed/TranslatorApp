using Moq;
using Backend.Data;
using Backend.Models;
using Backend.Services;
using Backend.DTOs.Translation;
using Microsoft.EntityFrameworkCore;

namespace TranslatorApp.Tests
{
	public class TranslationManagementServiceTests
	{
		private AppDbContext CreateContext()
		{
			var options = new DbContextOptionsBuilder<AppDbContext>()
				.UseInMemoryDatabase(Guid.NewGuid().ToString())
				.Options;
			return new AppDbContext(options);
		}

		[Fact]
		public async Task TranslateAndSaveAsync_ShouldSaveAndReturnTranslation()
		{
			var context = CreateContext();
			var mock = new Mock<ITranslationService>();
			mock.Setup(s => s.TranslateWithChatGptAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()))
				.ReturnsAsync("ChatGpt translated");
			mock.Setup(s => s.TranslateWithGoogleUnofficialAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()))
				.ReturnsAsync("(nem futtatva)");
			mock.Setup(s => s.TranslateWithDeepLAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()))
				.ReturnsAsync("(nem futtatva)");
			mock.Setup(s => s.TranslateWithMicrosoftAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()))
				.ReturnsAsync("(nem futtatva)");

			var service = new TranslationManagementService(context, mock.Object);
			var dto = new TranslationRequest
			{
				Text = "Hello",
				SourceLanguage = "en",
				TargetLanguage = "hu",
				UseChatGpt = true
			};

			var result = await service.TranslateAndSaveAsync(1, dto);

			Assert.Equal("Hello", result.OriginalText);
			Assert.Equal("ChatGpt translated", result.ChatGptTranslation);
		}

		[Fact]
		public async Task TranslateAndSaveAsync_ShouldHandleMultipleTranslators()
		{
			var context = CreateContext();
			var mock = new Mock<ITranslationService>();
			mock.Setup(s => s.TranslateWithChatGptAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).ReturnsAsync("chatgpt");
			mock.Setup(s => s.TranslateWithGoogleUnofficialAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).ReturnsAsync("google");
			mock.Setup(s => s.TranslateWithDeepLAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).ReturnsAsync("deepl");
			mock.Setup(s => s.TranslateWithMicrosoftAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).ReturnsAsync("microsoft");

			var service = new TranslationManagementService(context, mock.Object);
			var request = new TranslationRequest
			{
				Text = "Hello",
				SourceLanguage = "en",
				TargetLanguage = "hu",
				UseChatGpt = true,
				UseGoogle = true,
				UseDeepL = true,
				UseMicrosoft = true
			};

			var result = await service.TranslateAndSaveAsync(1, request);

			Assert.Equal("chatgpt", result.ChatGptTranslation);
			Assert.Equal("google", result.GoogleTranslation);
			Assert.Equal("deepl", result.DeepLTranslation);
			Assert.Equal("microsoft", result.MicrosoftTranslation);
		}

		[Fact]
		public async Task TranslateAndSaveAsync_ShouldReturnNemFuttatva_WhenFlagsFalse()
		{
			var context = CreateContext();
			var mock = new Mock<ITranslationService>();

			var service = new TranslationManagementService(context, mock.Object);
			var dto = new TranslationRequest
			{
				Text = "Hello",
				SourceLanguage = "en",
				TargetLanguage = "hu",
				UseChatGpt = false,
				UseGoogle = false,
				UseDeepL = false,
				UseMicrosoft = false
			};

			var result = await service.TranslateAndSaveAsync(1, dto);

			Assert.Equal("(nem futtatva)", result.ChatGptTranslation);
			Assert.Equal("(nem futtatva)", result.GoogleTranslation);
			Assert.Equal("(nem futtatva)", result.DeepLTranslation);
			Assert.Equal("(nem futtatva)", result.MicrosoftTranslation);
		}

		[Fact]
		public async Task TranslateAndSaveAsync_ShouldSaveToDatabaseProperly()
		{
			var context = CreateContext();
			var mock = new Mock<ITranslationService>();
			mock.Setup(s => s.TranslateWithChatGptAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()))
				.ReturnsAsync("Translated");

			var service = new TranslationManagementService(context, mock.Object);
			var request = new TranslationRequest
			{
				Text = "Check me",
				SourceLanguage = "en",
				TargetLanguage = "hu",
				UseChatGpt = true
			};

			await service.TranslateAndSaveAsync(1, request);
			var dbEntry = await context.Translations.FirstOrDefaultAsync();

			Assert.NotNull(dbEntry);
			Assert.Equal("Check me", dbEntry.OriginalText);
			Assert.Equal("Translated", dbEntry.ChatGptTranslation);
		}

		[Fact]
		public async Task GetUserTranslationsAsync_ShouldReturnOnlyOwn()
		{
			var context = CreateContext();
			context.Translations.AddRange(
				new Translation { Id = 1, UserId = 1, OriginalText = "A" },
				new Translation { Id = 2, UserId = 2, OriginalText = "B" }
			);
			await context.SaveChangesAsync();

			var service = new TranslationManagementService(context, Mock.Of<ITranslationService>());
			var result = await service.GetUserTranslationsAsync(1);

			Assert.Single(result);
			Assert.Equal("A", result.First().OriginalText);
		}

		[Fact]
		public async Task GetUserTranslationsAsync_ShouldReturnEmpty_WhenNoTranslationsExist()
		{
			var context = CreateContext();
			var service = new TranslationManagementService(context, Mock.Of<ITranslationService>());

			var result = await service.GetUserTranslationsAsync(42);

			Assert.Empty(result);
		}

		[Fact]
		public async Task GetAllTranslationsForAdminAsync_ShouldReturnAll()
		{
			var context = CreateContext();
			context.Users.Add(new User { Id = 1, Email = "user@example.com", PasswordHash = new byte[] { 0x00 }, PasswordSalt = new byte[] { 0x00 } });
			context.Users.Add(new User { Id = 2, Email = "other@example.com", PasswordHash = new byte[] { 0x00 }, PasswordSalt = new byte[] { 0x00 } });
			context.Translations.Add(new Translation { Id = 1, UserId = 1, OriginalText = "AdminTest" });
			context.Translations.Add(new Translation { Id = 2, UserId = 2, OriginalText = "AdminTest2" });
			await context.SaveChangesAsync();

			var service = new TranslationManagementService(context, Mock.Of<ITranslationService>());
			var result = await service.GetAllTranslationsForAdminAsync();

			Assert.Equal(2, result.Count);
			Assert.Contains(result, t => t.OriginalText == "AdminTest");
			Assert.Contains(result, t => t.OriginalText == "AdminTest2");
		}

		[Fact]
		public async Task DeleteTranslationAsync_ShouldRemoveTranslation_WhenUserOwnsIt()
		{
			var context = CreateContext();
			context.Users.Add(new User { Id = 1, Email = "user@example.com", PasswordHash = new byte[] { 0x00 }, PasswordSalt = new byte[] { 0x00 } });
			context.Translations.Add(new Translation { Id = 1, UserId = 1 });
			await context.SaveChangesAsync();

			var service = new TranslationManagementService(context, Mock.Of<ITranslationService>());
			await service.DeleteTranslationAsync(1, 1);

			Assert.Empty(context.Translations);
		}

		[Fact]
		public async Task DeleteTranslationAsync_ShouldThrow_WhenUserDoesNotOwn()
		{
			var context = CreateContext();
			context.Users.Add(new User { Id = 1, Email = "user@example.com", PasswordHash = new byte[] { 0x00 }, PasswordSalt = new byte[] { 0x00 } });
			context.Users.Add(new User { Id = 2, Email = "other@example.com", PasswordHash = new byte[] { 0x00 }, PasswordSalt = new byte[] { 0x00 } });
			context.Translations.Add(new Translation { Id = 1, UserId = 2 });

			await context.SaveChangesAsync();

			var service = new TranslationManagementService(context, Mock.Of<ITranslationService>());

			var ex = await Assert.ThrowsAsync<UnauthorizedAccessException>(() => service.DeleteTranslationAsync(1, 1));
			Assert.Equal("Csak a saját fordításaidat törölheted.", ex.Message);
		}


		[Fact]
		public async Task DeleteTranslationAsync_ShouldThrow_WhenTranslationNotFound()
		{
			var context = CreateContext();
			var service = new TranslationManagementService(context, Mock.Of<ITranslationService>());

			await Assert.ThrowsAsync<ArgumentException>(() => service.DeleteTranslationAsync(999, 1));
		}
	}
}