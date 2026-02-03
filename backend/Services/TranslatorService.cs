using Backend.Data;
using Backend.DTOs.Translators;
using Microsoft.EntityFrameworkCore;

namespace Backend.Services
{
    public class TranslatorService : ITranslatorService
    {
        private readonly AppDbContext _context;

        public TranslatorService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<TranslatorWithFeedbackDto?> GetWithFeedbacksByIdAsync(int id)
        {
            var translator = await _context.Translators
                .Include(t => t.Feedbacks)
                    .ThenInclude(f => f.Translation)
                        .ThenInclude(tr => tr!.User)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (translator == null) return null;

            return new TranslatorWithFeedbackDto
            {
                TranslatorId = translator.Id,
                TranslatorName = translator.Name ?? "Ismeretlen fordító",
                Feedbacks = translator.Feedbacks
                    .Where(f => f.Translation?.User != null)
                    .Select(f => new FeedbackWithUserDto
                    {
                        FeedbackId = f.Id,
                        Rating = f.Rating ?? 0,
                        Comment = f.Comment,
                        CreatedAt = f.CreatedAt,
                        UserId = f.Translation!.User!.Id,
                        UserEmail = f.Translation.User.Email ?? ""
                    }).ToList()
            };
        }

        public async Task<IEnumerable<TranslatorStatisticsDto>> GetStatisticsAsync()
        {
            var translators = await _context.Translators
                .Include(t => t.Feedbacks)
                .ToListAsync();

            return translators.Select(t => new TranslatorStatisticsDto
            {
                TranslatorId = t.Id,
                TranslatorName = t.Name ?? "Ismeretlen fordító",
                TotalFeedbacks = t.Feedbacks.Count,
                AverageRating = t.Feedbacks.Any(f => f.Rating.HasValue)
                    ? Math.Round(t.Feedbacks.Where(f => f.Rating.HasValue).Average(f => f.Rating!.Value), 2)
                    : 0,
                LastFeedbackDate = t.Feedbacks
                    .OrderByDescending(f => f.CreatedAt)
                    .FirstOrDefault()
                    ?.CreatedAt
            });
        }

        public async Task<TranslatorRatingDistributionDto?> GetRatingDistributionByIdAsync(int id)
        {
            var translator = await _context.Translators
                .Include(t => t.Feedbacks)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (translator == null) return null;

            var validFeedbacks = translator.Feedbacks
                .Where(f => f.Rating.HasValue)
                .ToList();

            var distribution = Enumerable.Range(1, 5)
                .ToDictionary(rating => rating, rating => validFeedbacks.Count(f => f.Rating == rating));

            double average = validFeedbacks.Any()
                ? Math.Round(validFeedbacks.Average(f => f.Rating!.Value), 2)
                : 0;

            return new TranslatorRatingDistributionDto
            {
                TranslatorId = translator.Id,
                TranslatorName = translator.Name ?? "Ismeretlen fordító",
                Distribution = distribution,
                AverageRating = average,
                Total = validFeedbacks.Count
            };
        }
    }
}