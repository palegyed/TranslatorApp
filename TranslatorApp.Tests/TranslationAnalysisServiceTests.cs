using Backend.Data;
using Backend.Models;
using Backend.Services;
using Microsoft.EntityFrameworkCore;
using Backend.DTOs.Analysis;

namespace TranslatorApp.Tests
{
	public class TranslationAnalysisServiceTests
	{
		private TranslationAnalysisService GetService(out AppDbContext context)
		{
			var options = new DbContextOptionsBuilder<AppDbContext>()
				.UseInMemoryDatabase(Guid.NewGuid().ToString())
				.Options;

			context = new AppDbContext(options);
			return new TranslationAnalysisService(context);
		}

		[Fact]
		public async Task AnalyzeAsync_ShouldReturnResults_ForOwnTranslation()
		{
			// Arrange
			var service = GetService(out var context);

			var user = new User
			{
				Id = 10,
				Email = "user@example.com",
				PasswordHash = new byte[] { 0x00 },
				PasswordSalt = new byte[] { 0x00 }
			};
			var translator1 = new Translator { Id = 1, Name = "Google Translate" };
			var translator2 = new Translator { Id = 2, Name = "DeepL" };

			var translation = new Translation
			{
				Id = 10,
				UserId = user.Id,
				OriginalText = "Hello",
				GoogleTranslation = "Helló",
				DeepLTranslation = "Helló"
			};

			context.Users.Add(user);
			context.Translators.AddRange(translator1, translator2);
			context.Translations.Add(translation);
			await context.SaveChangesAsync();

			var request = new AnalyzeRequest
			{
				ReferenceTranslatorName = "Google Translate",
				TranslationIds = new List<int> { translation.Id }
			};

			// Act
			var results = await service.AnalyzeAsync(user.Id, request);
			var googleResult = results.First(r => r.SourceTranslatorName == "Google Translate");
			var deeplResult = results.First(r => r.SourceTranslatorName == "DeepL");

			// Assert
			Assert.Equal(2, results.Count()); // Google Translate + DeepL
			Assert.All(results, r => Assert.Equal(translation.OriginalText, r.OriginalText));
			Assert.Contains(results, r => r.SourceTranslatorName == "Google Translate");
			Assert.Contains(results, r => r.SourceTranslatorName == "DeepL");
			// Assert metrikák
			Assert.Equal(1.0, googleResult.SimilarityToReference);
			Assert.Equal(1.0, googleResult.BleuScoreToReference);
			Assert.Equal(1.0, googleResult.LengthRatioToReference);
			Assert.Equal(1.0, googleResult.WordRatioToReference);

			Assert.Equal(1.0, deeplResult.SimilarityToReference);
			Assert.Equal(1.0, deeplResult.BleuScoreToReference);
			Assert.Equal(1.0, deeplResult.LengthRatioToReference);
			Assert.Equal(1.0, deeplResult.WordRatioToReference);
		}

		[Fact]
		public async Task AnalyzeAsync_ShouldThrow_WhenTranslationNotOwnedByUser()
		{
			// Arrange
			var service = GetService(out var context);

			var user = new User { Id = 20, Email = "user@example.com", PasswordHash = new byte[] { 0x00 }, PasswordSalt = new byte[] { 0x00 } };
			var otherUser = new User { Id = 30, Email = "other@example.com", PasswordHash = new byte[] { 0x00 }, PasswordSalt = new byte[] { 0x00 } };
			var translator = new Translator { Id = 1, Name = "Google Translate" };

			var translation = new Translation
			{
				Id = 20,
				UserId = otherUser.Id,
				OriginalText = "Hello",
				GoogleTranslation = "Helló"
			};

			context.Users.AddRange(user, otherUser);
			context.Translators.Add(translator);
			context.Translations.Add(translation);
			await context.SaveChangesAsync();

			var request = new AnalyzeRequest
			{
				ReferenceTranslatorName = "Google Translate",
				TranslationIds = new List<int> { translation.Id }
			};

			// Act & Assert
			await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
				service.AnalyzeAsync(user.Id, request));
		}

		[Fact]
		public async Task AnalyzeAsync_ShouldThrow_WhenReferenceTranslatorNotFound()
		{
			// Arrange
			var service = GetService(out var context);

			var user = new User { Id = 20, Email = "user@example.com", PasswordHash = new byte[] { 0x00 }, PasswordSalt = new byte[] { 0x00 } };
			var translator = new Translator { Id = 20, Name = "Some Other Translator" };

			var translation = new Translation
			{
				Id = 30,
				UserId = user.Id,
				OriginalText = "Hello",
				GoogleTranslation = "Helló"
			};

			context.Users.Add(user);
			context.Translators.Add(translator);
			context.Translations.Add(translation);
			await context.SaveChangesAsync();

			var request = new AnalyzeRequest
			{
				ReferenceTranslatorName = "NonExistent Translator",
				TranslationIds = new List<int> { translation.Id }
			};

			// Act & Assert
			await Assert.ThrowsAsync<ArgumentException>(() =>
				service.AnalyzeAsync(user.Id, request));
		}

		[Fact]
		public async Task AnalyzeAsync_ShouldSkipInvalidTranslations()
		{
			var service = GetService(out var context);

			var user = new User { Id = 1, Email = "user@example.com", PasswordHash = new byte[] { 0x00 }, PasswordSalt = new byte[] { 0x00 } };
			var translator1 = new Translator { Id = 1, Name = "Google Translate" };
			var translator2 = new Translator { Id = 2, Name = "DeepL" };

			var translation = new Translation
			{
				Id = 40,
				UserId = user.Id,
				OriginalText = "Test",
				GoogleTranslation = "    ",
				DeepLTranslation = "(nem futtatva)"
			};

			context.Users.Add(user);
			context.Translators.AddRange(translator1, translator2);
			context.Translations.Add(translation);
			await context.SaveChangesAsync();

			var request = new AnalyzeRequest
			{
				ReferenceTranslatorName = "Google Translate",
				TranslationIds = new List<int> { translation.Id }
			};

			var results = await service.AnalyzeAsync(user.Id, request);

			Assert.Empty(results);
		}

		[Fact]
		public async Task DeleteAnalysesByTranslationIdAsync_ShouldDelete_WhenUserOwnsTranslation()
		{
			var service = GetService(out var context);
			var user = new User { Id = 50, Email = "user@test.com", PasswordHash = new byte[] { 0x00 }, PasswordSalt = new byte[] { 0x00 } };
			var translator = new Translator { Id = 1, Name = "Google Translate" };
			var translation = new Translation { Id = 50, UserId = user.Id, OriginalText = "test" };
			var analysis = new Analysis
			{
				Id = 50,
				TranslationId = translation.Id,
				ReferenceTranslatorId = translator.Id,
				SourceTranslatorId = translator.Id,
				CreatedAt = DateTime.UtcNow
			};

			context.Users.Add(user);
			context.Translators.Add(translator);
			context.Translations.Add(translation);
			context.Analyses.Add(analysis);
			await context.SaveChangesAsync();

			await service.DeleteAnalysesByTranslationIdAsync(translation.Id, "Google Translate", user.Id);
			Assert.Empty(context.Analyses);
		}

		[Fact]
		public async Task DeleteAnalysesByTranslationIdAsync_ShouldThrow_WhenUserNotOwner()
		{
			var service = GetService(out var context);
			context.Users.AddRange(
				new User { Id = 60, Email = "user1@test.com", PasswordHash = new byte[] { 0x00 }, PasswordSalt = new byte[] { 0x00 } },
				new User { Id = 70, Email = "user2@test.com", PasswordHash = new byte[] { 0x00 }, PasswordSalt = new byte[] { 0x00 } }
			);
			context.Translators.Add(new Translator { Id = 1, Name = "Google Translate" });
			context.Translations.Add(new Translation { Id = 60, UserId = 60 });
			context.Analyses.Add(new Analysis { Id = 60, TranslationId = 60, ReferenceTranslatorId = 1, SourceTranslatorId = 1 });
			await context.SaveChangesAsync();

			await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
				service.DeleteAnalysesByTranslationIdAsync(60, "Google Translate", 70));
		}

		[Fact]
		public async Task DeleteAnalysesByTranslationIdAsync_ShouldThrow_WhenReferenceTranslatorNotFound()
		{
			var service = GetService(out var context);
			
			context.Translations.Add(new Translation { Id = 80, UserId = 80 });
			await context.SaveChangesAsync();

			await Assert.ThrowsAsync<ArgumentException>(() =>
				service.DeleteAnalysesByTranslationIdAsync(80, "MissingTranslator", 80));
		}

		[Fact]
		public async Task DeleteAnalysesByTranslationIdAsync_ShouldThrow_WhenTranslationNotFound()
		{
			var service = GetService(out var context);

			// Csak a translator létezik, translation nem
			context.Users.Add(new User { Id = 90, PasswordHash = new byte[] { 0x00 }, PasswordSalt = new byte[] { 0x00 } });
			context.Translators.Add(new Translator { Id = 1, Name = "Google Translate" });
			await context.SaveChangesAsync();

			await Assert.ThrowsAsync<ArgumentException>(() =>
				service.DeleteAnalysesByTranslationIdAsync(999, "Google Translate", 90));
		}

		[Fact]
		public async Task DeleteAnalysesByTranslationIdAsync_ShouldThrow_WhenNoAnalysesFound()
		{
			var service = GetService(out var context);

			var user = new User { Id = 100, PasswordHash = new byte[] { 0x00 }, PasswordSalt = new byte[] { 0x00 } };
			var translator = new Translator { Id = 1, Name = "Google Translate" };
			var translation = new Translation { Id = 100, UserId = user.Id };

			context.Users.Add(user);
			context.Translators.Add(translator);
			context.Translations.Add(translation);
			await context.SaveChangesAsync();

			await Assert.ThrowsAsync<ArgumentException>(() =>
				service.DeleteAnalysesByTranslationIdAsync(100, "Google Translate", user.Id));
		}

		[Fact]
		public async Task GetUserAnalysesAsync_ShouldReturnOnlyUsers()
		{
			var service = GetService(out var context);
			context.Users.Add(new User { Id = 110, PasswordHash = new byte[] { 0x00 }, PasswordSalt = new byte[] { 0x00 } });
			context.Translators.Add(new Translator { Id = 1, Name = "Google Translate" });
			context.Translations.AddRange(
				new Translation { Id = 110, UserId = 100, OriginalText = "abc", GoogleTranslation = "abc" },
				new Translation { Id = 120, UserId = 110, OriginalText = "xyz", GoogleTranslation = "xyz" }
			);
			context.Analyses.Add(new Analysis { Id = 110, TranslationId = 110, SourceTranslatorId = 1, ReferenceTranslatorId = 1 });
			context.Analyses.Add(new Analysis { Id = 120, TranslationId = 120, SourceTranslatorId = 1, ReferenceTranslatorId = 1 });
			await context.SaveChangesAsync();

			var results = await service.GetUserAnalysesAsync(110);
			Assert.Single(results);
			Assert.All(results, r => Assert.Equal(120, r.TranslationId));
		}

		[Fact]
		public async Task GetUserAnalysesAsync_ShouldReturnEmptyList_WhenUserHasNoAnalyses()
		{
			var service = GetService(out var context);
			context.Users.Add(new User { Id = 130, PasswordHash = new byte[] { 0x00 }, PasswordSalt = new byte[] { 0x00 } });
			await context.SaveChangesAsync();

			var result = await service.GetUserAnalysesAsync(130);
			Assert.Empty(result);
		}

		[Fact]
		public async Task GetAllAnalysesAsync_ShouldReturnAll()
		{
			var service = GetService(out var context);
			context.Users.Add(new User { Id = 1, Email = "user@test.com", PasswordHash = new byte[] { 0x00 }, PasswordSalt = new byte[] { 0x00 } });
			context.Translators.Add(new Translator { Id = 1, Name = "Google Translate" });
			context.Translations.Add(new Translation { Id = 140, UserId = 1, OriginalText = "text", GoogleTranslation = "text" });
			context.Analyses.Add(new Analysis { Id = 140, TranslationId = 140, SourceTranslatorId = 1, ReferenceTranslatorId = 1 });
			await context.SaveChangesAsync();

			var results = await service.GetAllAnalysesAsync();
			Assert.Single(results);
			Assert.Equal("user@test.com", results.First().UserEmail);
		}

		[Fact]
		public async Task GetAllAnalysesAsync_ShouldReturnEmptyList_WhenNoAnalysesExist()
		{
			var service = GetService(out var context);
			var result = await service.GetAllAnalysesAsync();
			Assert.Empty(result);
		}
	}
}