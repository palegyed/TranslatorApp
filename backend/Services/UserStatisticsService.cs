using Backend.Data;
using Backend.DTOs.User;
using Microsoft.EntityFrameworkCore;

namespace Backend.Services
{
    public class UserStatisticsService : IUserStatisticsService
    {
        private readonly AppDbContext _context;

        public UserStatisticsService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<UserFeedbackStatsDto> GetUserStatisticsAsync(int userId)
        {
            var myFeedbacks = await _context.Feedbacks
                .Include(f => f.Translation)
                .Where(f => f.Translation!.UserId == userId && f.Rating.HasValue)
                .ToListAsync();

            var totalFeedbacks = myFeedbacks.Count;
            var ratedTranslators = myFeedbacks.Select(f => f.TranslatorId).Distinct().Count();
            var averageRating = totalFeedbacks > 0
                ? Math.Round(myFeedbacks.Average(f => f.Rating!.Value), 2)
                : 0;
            var lastFeedbackAt = myFeedbacks.OrderByDescending(f => f.CreatedAt).FirstOrDefault()?.CreatedAt;

            return new UserFeedbackStatsDto
            {
                TotalFeedbacks = totalFeedbacks,
                RatedTranslators = ratedTranslators,
                AverageRating = averageRating,
                LastFeedbackAt = lastFeedbackAt
            };
        }

        public async Task<UserTranslationStatsDto> GetUserTranslationStatisticsAsync(int userId)
        {
            var translations = await _context.Translations
                .Where(t => t.UserId == userId)
                .ToListAsync();

            var totalTranslations = translations.Count;
            var averageCharacters = totalTranslations > 0
                ? translations.Average(t => t.OriginalText.Length)
                : 0;
            var lastTranslationAt = translations
                .OrderByDescending(t => t.CreatedAt)
                .FirstOrDefault()?.CreatedAt;

            var chatGptUses = translations.Count(t => !string.IsNullOrWhiteSpace(t.ChatGptTranslation) && t.ChatGptTranslation != "(nem futtatva)");
            var googleUses = translations.Count(t => !string.IsNullOrWhiteSpace(t.GoogleTranslation) && t.GoogleTranslation != "(nem futtatva)");
            var deepLUses = translations.Count(t => !string.IsNullOrWhiteSpace(t.DeepLTranslation) && t.DeepLTranslation != "(nem futtatva)");
            var microsoftUses = translations.Count(t => !string.IsNullOrWhiteSpace(t.MicrosoftTranslation) && t.MicrosoftTranslation != "(nem futtatva)");

            var mostCommonSource = translations
                .GroupBy(t => t.SourceLanguage)
                .OrderByDescending(g => g.Count())
                .FirstOrDefault()?.Key ?? "Nincs adat";

            var mostCommonTarget = translations
                .GroupBy(t => t.TargetLanguage)
                .OrderByDescending(g => g.Count())
                .FirstOrDefault()?.Key ?? "Nincs adat";

            return new UserTranslationStatsDto
            {
                TotalTranslations = totalTranslations,
                AverageCharacters = Math.Round(averageCharacters, 2),
                LastTranslationAt = lastTranslationAt,
                ChatGptUses = chatGptUses,
                GoogleUses = googleUses,
                DeepLUses = deepLUses,
                MicrosoftUses = microsoftUses,
                MostCommonSourceLanguage = mostCommonSource,
                MostCommonTargetLanguage = mostCommonTarget
            };
        }

        public async Task<UserAnalysisStatsDto> GetUserAnalysisStatisticsAsync(int userId)
        {
            var analyses = await _context.Analyses
                .Include(a => a.Translation)
                .Where(a => a.Translation!.UserId == userId)
                .ToListAsync();

            var uniqueTranslationReferencePairs = analyses
                .Select(a => new { a.TranslationId, a.ReferenceTranslatorId })
                .Distinct()
                .ToList();

            var totalAnalyses = uniqueTranslationReferencePairs.Count;

            var averageCharacters = totalAnalyses > 0
                ? uniqueTranslationReferencePairs
                    .Select(pair =>
                        analyses.First(a =>
                            a.TranslationId == pair.TranslationId &&
                            a.ReferenceTranslatorId == pair.ReferenceTranslatorId)
                        .Translation!.OriginalText.Length
                    )
                    .Average()
                : 0;

            var lastAnalysisAt = analyses
                .OrderByDescending(a => a.CreatedAt)
                .FirstOrDefault()
                ?.CreatedAt;

            var referenceUsage = uniqueTranslationReferencePairs
                .GroupBy(pair => pair.ReferenceTranslatorId)
                .Select(g => new
                {
                    TranslatorId = g.Key,
                    UsageCount = g.Count()
                })
                .ToList();

            var translatorNames = await _context.Translators
                .Where(t => referenceUsage.Select(r => r.TranslatorId).Contains(t.Id))
                .ToListAsync();

            var referenceUsageStats = referenceUsage
                .Select(u => new ReferenceUsageStat
                {
                    TranslatorName = translatorNames.FirstOrDefault(t => t.Id == u.TranslatorId)?.Name ?? "Ismeretlen",
                    UsageCount = u.UsageCount
                })
                .OrderByDescending(x => x.UsageCount)
                .ToList();

            return new UserAnalysisStatsDto
            {
                TotalAnalyses = totalAnalyses,
                AverageCharacters = Math.Round(averageCharacters, 2),
                LastAnalysisAt = lastAnalysisAt,
                ReferenceUsage = referenceUsageStats
            };
        }
    }
}
