using Backend.Data;
using Backend.Models;
using Backend.Services;
using Microsoft.EntityFrameworkCore;

namespace TranslatorApp.Tests
{
	public class TranslatorServiceTests
	{
		private AppDbContext CreateContext()
		{
			var options = new DbContextOptionsBuilder<AppDbContext>()
				.UseInMemoryDatabase(Guid.NewGuid().ToString())
				.Options;

			return new AppDbContext(options);
		}

		[Fact]
		public async Task GetWithFeedbacksByIdAsync_ShouldReturnFeedbacksWithUserData_WhenTranslatorExists()
		{
			var context = CreateContext();
			var translator = new Translator { Id = 1, Name = "Google Translate" };
			var user1 = new User { Id = 1, Email = "user1@example.com", PasswordHash = new byte[] { 0 }, PasswordSalt = new byte[] { 0 } };
			var user2 = new User { Id = 2, Email = "user2@example.com", PasswordHash = new byte[] { 0 }, PasswordSalt = new byte[] { 0 } };
			var translation1 = new Translation { UserId = user1.Id, User = user1 };
			var translation2 = new Translation { UserId = user2.Id, User = user2 };
			var feedback1 = new Feedback { Id = 1, TranslatorId = translator.Id, Translation = translation1, Rating = 4, Comment = "Great", CreatedAt = DateTime.UtcNow };
			var feedback2 = new Feedback { Id = 2, TranslatorId = translator.Id, Translation = translation2, Rating = 5, Comment = "Excellent", CreatedAt = DateTime.UtcNow };

			context.Translators.Add(translator);
			context.Users.AddRange(user1, user2);
			context.Translations.AddRange(translation1, translation2);
			context.Feedbacks.AddRange(feedback1, feedback2);
			await context.SaveChangesAsync();

			var service = new TranslatorService(context);
			var result = await service.GetWithFeedbacksByIdAsync(1);

			Assert.NotNull(result);
			Assert.Equal(1, result.TranslatorId);
			Assert.Equal("Google Translate", result.TranslatorName);
			Assert.Equal(2, result.Feedbacks.Count);
		}

		[Fact]
		public async Task GetWithFeedbacksByIdAsync_ShouldReturnNull_WhenTranslatorDoesNotExist()
		{
			var context = CreateContext();
			var service = new TranslatorService(context);
			var result = await service.GetWithFeedbacksByIdAsync(999);
			Assert.Null(result);
		}

		[Fact]
		public async Task GetStatisticsAsync_ShouldReturnCorrectStats()
		{
			var context = CreateContext();
			var translator = new Translator { Id = 1, Name = "DeepL" };
			var feedback1 = new Feedback { Id = 1, TranslatorId = 1, Rating = 4, CreatedAt = new DateTime(2025, 5, 6) };
			var feedback2 = new Feedback { Id = 2, TranslatorId = 1, Rating = 5, CreatedAt = new DateTime(2025, 5, 7) };

			context.Translators.Add(translator);
			context.Feedbacks.AddRange(feedback1, feedback2);
			await context.SaveChangesAsync();

			var service = new TranslatorService(context);
			var result = (await service.GetStatisticsAsync()).First();

			Assert.Equal(2, result.TotalFeedbacks);
			Assert.Equal(4.5, result.AverageRating);
			Assert.Equal(new DateTime(2025, 5, 7), result.LastFeedbackDate);
		}

		[Fact]
		public async Task GetStatisticsAsync_ShouldReturnZeroes_WhenNoFeedbacksExist()
		{
			var context = CreateContext();
			context.Translators.Add(new Translator { Id = 1, Name = "EmptyBot" });
			await context.SaveChangesAsync();

			var service = new TranslatorService(context);
			var result = (await service.GetStatisticsAsync()).First();

			Assert.Equal(0, result.TotalFeedbacks);
			Assert.Equal(0, result.AverageRating);
			Assert.Null(result.LastFeedbackDate);
		}

		[Fact]
		public async Task GetRatingDistributionByIdAsync_ShouldReturnCorrectDistribution()
		{
			var context = CreateContext();
			var translator = new Translator { Id = 1, Name = "Microsoft Translator" };
			var feedbacks = new List<Feedback>
			{
				new Feedback { TranslatorId = translator.Id, Rating = 3 },
				new Feedback { TranslatorId = translator.Id, Rating = 4 },
				new Feedback { TranslatorId = translator.Id, Rating = 3 },
				new Feedback { TranslatorId = translator.Id, Rating = 5 }
			};

			context.Translators.Add(translator);
			context.Feedbacks.AddRange(feedbacks);
			await context.SaveChangesAsync();

			var service = new TranslatorService(context);
			var result = await service.GetRatingDistributionByIdAsync(1);

			Assert.NotNull(result);
			Assert.Equal(4, result.Total);
			Assert.Equal(3.75, result.AverageRating);
			Assert.Equal(2, result.Distribution[3]);
			Assert.Equal(1, result.Distribution[4]);
			Assert.Equal(1, result.Distribution[5]);
		}

		[Fact]
		public async Task GetRatingDistributionByIdAsync_ShouldReturnNull_WhenTranslatorDoesNotExist()
		{
			var context = CreateContext();
			var service = new TranslatorService(context);

			var result = await service.GetRatingDistributionByIdAsync(404);
			Assert.Null(result);
		}

		[Fact]
		public async Task GetRatingDistributionByIdAsync_ShouldReturnEmptyDistribution_WhenNoRatings()
		{
			var context = CreateContext();
			context.Translators.Add(new Translator { Id = 1, Name = "Unrated" });
			await context.SaveChangesAsync();

			var service = new TranslatorService(context);
			var result = await service.GetRatingDistributionByIdAsync(1);

			Assert.NotNull(result);
			Assert.Equal(0, result.Total);
			Assert.All(result.Distribution.Values, count => Assert.Equal(0, count));
		}
	}
}