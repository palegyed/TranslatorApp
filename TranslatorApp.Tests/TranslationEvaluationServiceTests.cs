using Backend.Data;
using Backend.Models;
using Backend.Services;
using Microsoft.EntityFrameworkCore;
using Backend.DTOs.Evaluation;

namespace TranslatorApp.Tests
{
	public class TranslationEvaluationServiceTests
	{
		private TranslationEvaluationService GetService(out AppDbContext context)
		{
			var options = new DbContextOptionsBuilder<AppDbContext>()
				.UseInMemoryDatabase(Guid.NewGuid().ToString())
				.Options;

			context = new AppDbContext(options);
			return new TranslationEvaluationService(context);
		}

		[Fact]
		public async Task EvaluateTranslationAsync_ShouldReturnDto_WhenValid()
		{
			var service = GetService(out var context);
			var user = new User { Id = 1, Email = "user@example.com", PasswordHash = new byte[] { 0x00 }, PasswordSalt = new byte[] { 0x00 } };
			var translator = new Translator { Id = 1, Name = "DeepL" };
			var translation = new Translation { Id = 1, UserId = 1, OriginalText = "Hello", DeepLTranslation = "Helló" };
			context.Users.Add(user);
			context.Translators.Add(translator);
			context.Translations.Add(translation);
			await context.SaveChangesAsync();

			var result = await service.EvaluateTranslationAsync(1, new TranslationEvaluationRequest
			{
				TranslationId = 1,
				TranslatorName = "DeepL",
				Rating = 5,
				Comment = "Nice job"
			});

			Assert.Equal(1, result.TranslationId);
			Assert.Equal("DeepL", result.TranslatorName);
			Assert.Equal(5, result.Rating);
			Assert.Equal("Nice job", result.Comment);
			Assert.Equal("Helló", result.TranslatedText);
		}

		[Fact]
		public async Task EvaluateTranslationAsync_ShouldUpdate_WhenSameTranslatorIsEvaluatedAgain()
		{
			var service = GetService(out var context);
			var user = new User { Id = 1, Email = "user@example.com", PasswordHash = new byte[] { 0x00 }, PasswordSalt = new byte[] { 0x00 } };
			var translator = new Translator { Id = 1, Name = "DeepL" };
			var translation = new Translation { Id = 1, UserId = 1, DeepLTranslation = "Helló" };

			context.Users.Add(user);
			context.Translators.Add(translator);
			context.Translations.Add(translation);
			await context.SaveChangesAsync();

			await service.EvaluateTranslationAsync(1, new TranslationEvaluationRequest
			{
				TranslationId = 1,
				TranslatorName = "DeepL",
				Rating = 3,
				Comment = "First"
			});

			await service.EvaluateTranslationAsync(1, new TranslationEvaluationRequest
			{
				TranslationId = 1,
				TranslatorName = "DeepL",
				Rating = 5,
				Comment = "Updated"
			});

			var feedbacks = context.Feedbacks.ToList();
			Assert.Single(feedbacks);
			Assert.Equal(5, feedbacks[0].Rating);
			Assert.Equal("Updated", feedbacks[0].Comment);
		}

		[Fact]
		public async Task EvaluateTranslationAsync_ShouldThrow_WhenTranslationNotExists()
		{
			var service = GetService(out var context);
			await Assert.ThrowsAsync<ArgumentException>(() =>
				service.EvaluateTranslationAsync(1, new TranslationEvaluationRequest
				{
					TranslationId = 999,
					TranslatorName = "DeepL",
					Rating = 5,
					Comment = "Invalid"
				}));
		}

		[Fact]
		public async Task EvaluateTranslationAsync_ShouldThrow_WhenTranslationNotOwned()
		{
			var service = GetService(out var context);
			context.Translations.Add(new Translation { Id = 1, UserId = 2 });
			await context.SaveChangesAsync();

			await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
				service.EvaluateTranslationAsync(1, new TranslationEvaluationRequest { TranslationId = 1, TranslatorName = "DeepL", Rating = 5 }));
		}

		[Fact]
		public async Task UpdateEvaluationAsync_ShouldModifyFeedback()
		{
			var service = GetService(out var context);
			var user = new User { Id = 1, Email = "user@example.com", PasswordHash = new byte[] { 0x00 }, PasswordSalt = new byte[] { 0x00 } };
			var translator = new Translator { Id = 1, Name = "DeepL" };
			var translation = new Translation { Id = 1, UserId = 1, OriginalText = "Hello", DeepLTranslation = "Helló" };
			var feedback = new Feedback { Id = 1, TranslationId = 1, TranslatorId = 1, Rating = 3, Comment = "OK", CreatedAt = DateTime.UtcNow };
			context.Users.Add(user);
			context.Translators.Add(translator);
			context.Translations.Add(translation);
			context.Feedbacks.Add(feedback);
			await context.SaveChangesAsync();

			var updated = await service.UpdateEvaluationAsync(1, 1, new UpdateEvaluationRequest { Rating = 4, Comment = "Better" });

			Assert.Equal(4, updated.Rating);
			Assert.Equal("Better", updated.Comment);
		}

		[Fact]
		public async Task UpdateEvaluationAsync_ShouldModifyFeedback_AndUpdateCreatedAt()
		{
			var service = GetService(out var context);
			var user = new User { Id = 1, Email = "user@example.com", PasswordHash = new byte[] { 0x00 }, PasswordSalt = new byte[] { 0x00 } };
			var translator = new Translator { Id = 1, Name = "DeepL" };
			var translation = new Translation { Id = 1, UserId = 1 };
			var originalCreatedAt = DateTime.UtcNow.AddHours(-1);

			var feedback = new Feedback
			{
				Id = 1,
				TranslationId = 1,
				TranslatorId = 1,
				Rating = 3,
				Comment = "Initial",
				CreatedAt = originalCreatedAt
			};

			context.Users.Add(user);
			context.Translators.Add(translator);
			context.Translations.Add(translation);
			context.Feedbacks.Add(feedback);
			await context.SaveChangesAsync();

			var updated = await service.UpdateEvaluationAsync(1, 1, new UpdateEvaluationRequest { Rating = 5, Comment = "Updated" });

			Assert.Equal(5, updated.Rating);
			Assert.Equal("Updated", updated.Comment);
			Assert.True(updated.CreatedAt > originalCreatedAt);
		}

		[Fact]
		public async Task UpdateEvaluationAsync_ShouldThrow_WhenEvaluationNotExists()
		{
			var service = GetService(out var context);
			await Assert.ThrowsAsync<ArgumentException>(() =>
				service.UpdateEvaluationAsync(999, 1, new UpdateEvaluationRequest { Rating = 4, Comment = "Missing" }));
		}

		[Fact]
		public async Task UpdateEvaluationAsync_ShouldThrow_WhenNotOwner()
		{
			var service = GetService(out var context);
			var translation = new Translation { Id = 1, UserId = 2 };
			var feedback = new Feedback { Id = 1, TranslationId = 1 };
			context.Translations.Add(translation);
			context.Feedbacks.Add(feedback);
			await context.SaveChangesAsync();

			await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
				service.UpdateEvaluationAsync(1, 1, new UpdateEvaluationRequest { Rating = 3 }));
		}

		[Fact]
		public async Task DeleteEvaluationAsync_ShouldRemoveFeedback()
		{
			var service = GetService(out var context);
			var translation = new Translation { Id = 1, UserId = 1 };
			var feedback = new Feedback { Id = 1, TranslationId = 1 };
			context.Translations.Add(translation);
			context.Feedbacks.Add(feedback);
			await context.SaveChangesAsync();

			await service.DeleteEvaluationAsync(1, 1);
			Assert.Empty(context.Feedbacks);
		}

		[Fact]
		public async Task DeleteEvaluationAsync_ShouldThrow_WhenEvaluationNotExists()
		{
			var service = GetService(out var context);
			await Assert.ThrowsAsync<ArgumentException>(() => service.DeleteEvaluationAsync(999, 1));
		}

		[Fact]
		public async Task DeleteEvaluationAsync_ShouldThrow_WhenNotOwner()
		{
			var service = GetService(out var context);
			var translation = new Translation { Id = 1, UserId = 2 };
			var feedback = new Feedback { Id = 1, TranslationId = 1 };
			context.Translations.Add(translation);
			context.Feedbacks.Add(feedback);
			await context.SaveChangesAsync();

			await Assert.ThrowsAsync<UnauthorizedAccessException>(() => service.DeleteEvaluationAsync(1, 1));
		}

		[Fact]
		public async Task GetUserEvaluationsAsync_ShouldReturnOnlyOwned()
		{
			var service = GetService(out var context);
			var translation1 = new Translation { Id = 1, UserId = 1 };
			var translation2 = new Translation { Id = 2, UserId = 2 };
			var f1 = new Feedback { Id = 1, TranslationId = 1 };
			var f2 = new Feedback { Id = 2, TranslationId = 2 };
			context.Translations.AddRange(translation1, translation2);
			context.Feedbacks.AddRange(f1, f2);
			await context.SaveChangesAsync();

			var result = await service.GetUserEvaluationsAsync(1);
			Assert.Single(result);
			Assert.Equal(1, result.First().TranslationId);
		}

		[Fact]
		public async Task GetAllEvaluationsAsync_ShouldReturnAll()
		{
			var service = GetService(out var context);
			var user = new User { Id = 1, Email = "user@example.com", PasswordHash = new byte[] { 0x00 }, PasswordSalt = new byte[] { 0x00 }};
			var translation = new Translation { Id = 1, UserId = 1, OriginalText = "Hello" };
			var translator = new Translator { Id = 1, Name = "Google Translate" };
			var feedback = new Feedback { Id = 1, TranslationId = 1, TranslatorId = 1, Rating = 4, Comment = "Nice" };
			context.Users.Add(user);
			context.Translators.Add(translator);
			context.Translations.Add(translation);
			context.Feedbacks.Add(feedback);
			await context.SaveChangesAsync();

			var result = await service.GetAllEvaluationsAsync();
			Assert.Single(result);
		}
	}
}