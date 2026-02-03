using Backend.Data;
using Backend.DTOs.Evaluation;
using Backend.Models;
using Microsoft.EntityFrameworkCore;

namespace Backend.Services
{
    public class TranslationEvaluationService : ITranslationEvaluationService
    {
        private readonly AppDbContext _context;

        public TranslationEvaluationService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<TranslationEvaluationResponseDto> EvaluateTranslationAsync(int userId, TranslationEvaluationRequest request)
        {
            var translation = await _context.Translations
                .FirstOrDefaultAsync(t => t.Id == request.TranslationId);

            if (translation == null)
                throw new ArgumentException("Nem található a megadott fordítás.");

            if (translation.UserId != userId)
                throw new UnauthorizedAccessException("Nem értékelheted más fordítását.");

            var translator = await _context.Translators
                .FirstOrDefaultAsync(t => t.Name == request.TranslatorName);

            if (translator == null)
                throw new ArgumentException("Nem található a megadott fordító.");

            var existing = await _context.Feedbacks
                .FirstOrDefaultAsync(f => f.TranslationId == request.TranslationId && f.TranslatorId == translator.Id);

            if (existing != null)
            {
                existing.Rating = request.Rating;
                existing.Comment = request.Comment;
                existing.CreatedAt = DateTime.UtcNow;
            }
            else
            {
                existing = new Feedback
                {
                    TranslationId = request.TranslationId,
                    TranslatorId = translator.Id,
                    Rating = request.Rating,
                    Comment = request.Comment,
                    CreatedAt = DateTime.UtcNow
                };
                _context.Feedbacks.Add(existing);
            }

            await _context.SaveChangesAsync();

            return new TranslationEvaluationResponseDto
            {
                Id = existing.Id,
                TranslatorName = translator.Name,
                TranslationId = existing.TranslationId,
                Rating = existing.Rating,
                Comment = existing.Comment,
                CreatedAt = existing.CreatedAt,
                OriginalText = translation.OriginalText,
                TranslatedText = translator.Name switch
                {
                    "ChatGpt" => translation.ChatGptTranslation,
                    "Google Translate" => translation.GoogleTranslation,
                    "Microsoft Translator" => translation.MicrosoftTranslation,
                    "DeepL" => translation.DeepLTranslation,
                    _ => null
                }
            };
        }

        public async Task<TranslationEvaluationResponseDto> UpdateEvaluationAsync(int evaluationId, int userId, UpdateEvaluationRequest request)
        {
            var evaluation = await _context.Feedbacks
                .Include(f => f.Translation)
                .Include(f => f.Translator)
                .FirstOrDefaultAsync(f => f.Id == evaluationId);

            if (evaluation == null)
                throw new ArgumentException("Az értékelés nem található.");

            if (evaluation.Translation?.UserId != userId)
                throw new UnauthorizedAccessException("Csak a saját értékelésedet módosíthatod.");

            evaluation.Rating = request.Rating;
            evaluation.Comment = request.Comment;
            evaluation.CreatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return new TranslationEvaluationResponseDto
            {
                Id = evaluation.Id,
                TranslatorName = evaluation.Translator?.Name ?? "Ismeretlen fordító",
                TranslationId = evaluation.TranslationId,
                Rating = evaluation.Rating,
                Comment = evaluation.Comment,
                CreatedAt = evaluation.CreatedAt,
                OriginalText = evaluation.Translation?.OriginalText,
                TranslatedText = evaluation.Translator?.Name switch
                {
                    "ChatGpt" => evaluation.Translation?.ChatGptTranslation,
                    "Google Translate" => evaluation.Translation?.GoogleTranslation,
                    "Microsoft Translator" => evaluation.Translation?.MicrosoftTranslation,
                    "DeepL" => evaluation.Translation?.DeepLTranslation,
                    _ => null
                }
            };
        }

        public async Task DeleteEvaluationAsync(int evaluationId, int userId)
        {
            var evaluation = await _context.Feedbacks
                .Include(f => f.Translation)
                .FirstOrDefaultAsync(f => f.Id == evaluationId);

            if (evaluation == null)
                throw new ArgumentException("Az értékelés nem található.");

            if (evaluation.Translation?.UserId != userId)
                throw new UnauthorizedAccessException("Csak a saját értékelésedet törölheted.");

            _context.Feedbacks.Remove(evaluation);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<TranslationEvaluationResponseDto>> GetUserEvaluationsAsync(int userId)
        {
            var myTranslationIds = await _context.Translations
                .Where(t => t.UserId == userId)
                .Select(t => t.Id)
                .ToListAsync();

            var evaluations = await _context.Feedbacks
                .Include(e => e.Translation)
                .Include(e => e.Translator)
                .Where(e => myTranslationIds.Contains(e.TranslationId))
                .OrderByDescending(e => e.CreatedAt)
                .ToListAsync();

            return evaluations.Select(e => new TranslationEvaluationResponseDto
            {
                Id = e.Id,
                TranslationId = e.TranslationId,
                TranslatorName = e.Translator?.Name ?? "Ismeretlen fordító",
                Rating = e.Rating,
                Comment = e.Comment,
                CreatedAt = e.CreatedAt,
                OriginalText = e.Translation?.OriginalText,
                TranslatedText = e.Translator?.Name switch
                {
                    "ChatGpt" => e.Translation?.ChatGptTranslation,
                    "Google Translate" => e.Translation?.GoogleTranslation,
                    "Microsoft Translator" => e.Translation?.MicrosoftTranslation,
                    "DeepL" => e.Translation?.DeepLTranslation,
                    _ => null
                }
            });
        }

        public async Task<IEnumerable<TranslationEvaluationAdminResponseDto>> GetAllEvaluationsAsync()
        {
            var evaluations = await _context.Feedbacks
                .Include(e => e.Translation!)
                    .ThenInclude(t => t.User!)
                .Include(e => e.Translator)
                .OrderByDescending(e => e.CreatedAt)
                .ToListAsync();

            return evaluations.Select(e => new TranslationEvaluationAdminResponseDto
            {
                EvaluationId = e.Id,
                TranslationId = e.TranslationId,
                TranslatorId = e.TranslatorId ?? 0,
                TranslatorName = e.Translator?.Name ?? "Ismeretlen fordító",
                SourceLanguage = e.Translation?.SourceLanguage,
                TargetLanguage = e.Translation?.TargetLanguage,
                OriginalText = e.Translation?.OriginalText,
                TranslatedText = e.Translator?.Name switch
                {
                    "ChatGpt" => e.Translation?.ChatGptTranslation,
                    "Google Translate" => e.Translation?.GoogleTranslation,
                    "Microsoft Translator" => e.Translation?.MicrosoftTranslation,
                    "DeepL" => e.Translation?.DeepLTranslation,
                    _ => null
                },
                Rating = e.Rating,
                Comment = e.Comment,
                CreatedAt = e.CreatedAt,
                UserId = e.Translation?.UserId ?? 0,
                UserEmail = e.Translation?.User?.Email
            });
        }
    }
}