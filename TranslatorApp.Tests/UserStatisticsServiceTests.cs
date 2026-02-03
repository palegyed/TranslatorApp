using Xunit;
using Backend.Data;
using Backend.Models;
using Backend.Services;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TranslatorApp.Tests
{
	public class UserStatisticsServiceTests
	{
		private AppDbContext CreateContext()
		{
			var options = new DbContextOptionsBuilder<AppDbContext>()
				.UseInMemoryDatabase(Guid.NewGuid().ToString())
				.Options;

			return new AppDbContext(options);
		}

		[Fact]
		public async Task GetUserStatisticsAsync_ShouldReturnCorrectStats()
		{
			var context = CreateContext();
			var user = new User { Id = 1, Email = "user@example.com", PasswordHash = new byte[] { 0 }, PasswordSalt = new byte[] { 0 } };
			var translation = new Translation { Id = 1, UserId = 1, User = user };
			var feedback1 = new Feedback { Translation = translation, Rating = 4, TranslatorId = 1, CreatedAt = new DateTime(2025, 5, 6) };
			var feedback2 = new Feedback { Translation = translation, Rating = 5, TranslatorId = 2, CreatedAt = new DateTime(2025, 5, 7) };

			context.Users.Add(user);
			context.Translations.Add(translation);
			context.Feedbacks.AddRange(feedback1, feedback2);
			await context.SaveChangesAsync();

			var service = new UserStatisticsService(context);
			var result = await service.GetUserStatisticsAsync(1);

			Assert.Equal(2, result.TotalFeedbacks);
			Assert.Equal(2, result.RatedTranslators);
			Assert.Equal(4.5, result.AverageRating);
			Assert.Equal(new DateTime(2025, 5, 7), result.LastFeedbackAt);
		}

		[Fact]
		public async Task GetUserStatisticsAsync_ShouldReturnZero_WhenNoFeedbacksExist()
		{
			var context = CreateContext();
			var user = new User { Id = 1, Email = "user@example.com", PasswordHash = new byte[] { 0 }, PasswordSalt = new byte[] { 0 } };
			context.Users.Add(user);
			await context.SaveChangesAsync();

			var service = new UserStatisticsService(context);
			var result = await service.GetUserStatisticsAsync(1);

			Assert.Equal(0, result.TotalFeedbacks);
			Assert.Equal(0, result.RatedTranslators);
			Assert.Equal(0, result.AverageRating);
			Assert.Null(result.LastFeedbackAt);
		}

		[Fact]
		public async Task GetUserStatisticsAsync_ShouldReturnDefault_WhenUserDoesNotExist()
		{
			var context = CreateContext();
			var service = new UserStatisticsService(context);

			var result = await service.GetUserStatisticsAsync(999);

			Assert.Equal(0, result.TotalFeedbacks);
		}

		[Fact]
		public async Task GetUserTranslationStatisticsAsync_ShouldReturnCorrectStats()
		{
			var context = CreateContext();
			var user = new User { Id = 1, Email = "user1@example.com", PasswordHash = new byte[] { 0 }, PasswordSalt = new byte[] { 0 } };
			var translations = new List<Translation>
			{
				new Translation
				{
					UserId = 1, OriginalText = "Hello", CreatedAt = new DateTime(2025, 5, 6),
					ChatGptTranslation = "Helló", GoogleTranslation = "(nem futtatva)", DeepLTranslation = "Helló", MicrosoftTranslation = "",
					SourceLanguage = "en", TargetLanguage = "hu"
				},
				new Translation
				{
					UserId = 1, OriginalText = "Good morning", CreatedAt = new DateTime(2025, 5, 8),
					ChatGptTranslation = "(nem futtatva)", GoogleTranslation = "Jó reggelt", DeepLTranslation = "", MicrosoftTranslation = "Jó reggelt",
					SourceLanguage = "en", TargetLanguage = "hu"
				}
			};

			context.Users.Add(user);
			context.Translations.AddRange(translations);
			await context.SaveChangesAsync();

			var service = new UserStatisticsService(context);
			var result = await service.GetUserTranslationStatisticsAsync(1);

			Assert.Equal(2, result.TotalTranslations);
			Assert.Equal(8.5, result.AverageCharacters);
			Assert.Equal(new DateTime(2025, 5, 8), result.LastTranslationAt);
			Assert.Equal(1, result.ChatGptUses);
			Assert.Equal(1, result.GoogleUses);
			Assert.Equal(1, result.DeepLUses);
			Assert.Equal(1, result.MicrosoftUses);
			Assert.Equal("en", result.MostCommonSourceLanguage);
			Assert.Equal("hu", result.MostCommonTargetLanguage);
		}

		[Fact]
		public async Task GetUserTranslationStatisticsAsync_ShouldReturnZero_WhenNoTranslationsExist()
		{
			var context = CreateContext();
			var user = new User { Id = 1, Email = "user@example.com", PasswordHash = new byte[] { 0 }, PasswordSalt = new byte[] { 0 } };
			context.Users.Add(user);
			await context.SaveChangesAsync();

			var service = new UserStatisticsService(context);
			var result = await service.GetUserTranslationStatisticsAsync(1);

			Assert.Equal(0, result.TotalTranslations);
			Assert.Equal(0, result.AverageCharacters);
			Assert.Null(result.LastTranslationAt);
			Assert.Equal(0, result.ChatGptUses);
			Assert.Equal(0, result.GoogleUses);
			Assert.Equal(0, result.DeepLUses);
			Assert.Equal(0, result.MicrosoftUses);
			Assert.Equal("Nincs adat", result.MostCommonSourceLanguage);
			Assert.Equal("Nincs adat", result.MostCommonTargetLanguage);
		}

		[Fact]
		public async Task GetUserAnalysisStatisticsAsync_ShouldReturnCorrectStats()
		{
			var context = CreateContext();
			var user = new User { Id = 1, Email = "user1@example.com", PasswordHash = new byte[] { 0 }, PasswordSalt = new byte[] { 0 } };
			var translation1 = new Translation { Id = 1, UserId = 1, OriginalText = "Hello" };
			var translation2 = new Translation { Id = 2, UserId = 1, OriginalText = "Good morning" };
			var translator1 = new Translator { Id = 1, Name = "Google" };
			var translator2 = new Translator { Id = 2, Name = "DeepL" };

			var analyses = new List<Analysis>
			{
				new Analysis { Translation = translation1, TranslationId = 1, ReferenceTranslatorId = 1, CreatedAt = new DateTime(2025, 5, 9) },
				new Analysis { Translation = translation2, TranslationId = 2, ReferenceTranslatorId = 2, CreatedAt = new DateTime(2025, 5, 10) },
				new Analysis { Translation = translation1, TranslationId = 1, ReferenceTranslatorId = 1, CreatedAt = new DateTime(2025, 5, 11) },
            };

			context.Users.Add(user);
			context.Translations.AddRange(translation1, translation2);
			context.Translators.AddRange(translator1, translator2);
			context.Analyses.AddRange(analyses);
			await context.SaveChangesAsync();

			var service = new UserStatisticsService(context);
			var result = await service.GetUserAnalysisStatisticsAsync(1);

			Assert.Equal(2, result.TotalAnalyses);
			Assert.Equal(8.5, result.AverageCharacters);
			Assert.Equal(new DateTime(2025, 5, 11), result.LastAnalysisAt);
			Assert.Equal(2, result.ReferenceUsage.Count);
			Assert.Contains(result.ReferenceUsage, r => r.TranslatorName == "Google" && r.UsageCount == 1);
			Assert.Contains(result.ReferenceUsage, r => r.TranslatorName == "DeepL" && r.UsageCount == 1);
		}

		[Fact]
		public async Task GetUserAnalysisStatisticsAsync_ShouldReturnZero_WhenNoAnalysesExist()
		{
			var context = CreateContext();
			var user = new User { Id = 1, Email = "user@example.com", PasswordHash = new byte[] { 0 }, PasswordSalt = new byte[] { 0 } };
			context.Users.Add(user);
			await context.SaveChangesAsync();

			var service = new UserStatisticsService(context);
			var result = await service.GetUserAnalysisStatisticsAsync(1);

			Assert.Equal(0, result.TotalAnalyses);
			Assert.Equal(0, result.AverageCharacters);
			Assert.Null(result.LastAnalysisAt);
			Assert.Empty(result.ReferenceUsage);
		}
	}
}