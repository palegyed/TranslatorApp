using Backend.Data;
using Backend.DTOs.Translation;
using Backend.Models;
using Microsoft.EntityFrameworkCore;

namespace Backend.Services
{
    public class TranslationManagementService : ITranslationManagementService
    {
        private readonly AppDbContext _context;
        private readonly ITranslationService _translator;

        public TranslationManagementService(AppDbContext context, ITranslationService translator)
        {
            _context = context;
            _translator = translator;
        }

        public async Task<TranslationResponseDto> TranslateAndSaveAsync(int userId, TranslationRequest request)
        {
            var chatGptTask = request.UseChatGpt
                ? _translator.TranslateWithChatGptAsync(request.Text, request.SourceLanguage, request.TargetLanguage)
                : Task.FromResult("(nem futtatva)");

            var googleTask = request.UseGoogle
                ? _translator.TranslateWithGoogleUnofficialAsync(request.Text, request.SourceLanguage, request.TargetLanguage)
                : Task.FromResult("(nem futtatva)");

            var deepLTask = request.UseDeepL
                ? _translator.TranslateWithDeepLAsync(request.Text, request.SourceLanguage, request.TargetLanguage)
                : Task.FromResult("(nem futtatva)");

            var microsoftTask = request.UseMicrosoft
                ? _translator.TranslateWithMicrosoftAsync(request.Text, request.SourceLanguage, request.TargetLanguage)
                : Task.FromResult("(nem futtatva)");

            await Task.WhenAll(chatGptTask, googleTask, deepLTask, microsoftTask);

            var translation = new Translation
            {
                OriginalText = request.Text,
                SourceLanguage = request.SourceLanguage,
                TargetLanguage = request.TargetLanguage,
                ChatGptTranslation = chatGptTask.Result,
                GoogleTranslation = googleTask.Result,
                DeepLTranslation = deepLTask.Result,
                MicrosoftTranslation = microsoftTask.Result,
                CreatedAt = DateTime.UtcNow,
                UserId = userId
            };

            _context.Translations.Add(translation);
            await _context.SaveChangesAsync();

            return new TranslationResponseDto
            {
                Id = translation.Id,
                OriginalText = translation.OriginalText,
                SourceLanguage = translation.SourceLanguage,
                TargetLanguage = translation.TargetLanguage,
                ChatGptTranslation = translation.ChatGptTranslation,
                GoogleTranslation = translation.GoogleTranslation,
                DeepLTranslation = translation.DeepLTranslation,
                MicrosoftTranslation = translation.MicrosoftTranslation,
                CreatedAt = translation.CreatedAt
            };
        }

        public async Task<List<TranslationResponseDto>> GetUserTranslationsAsync(int userId)
        {
            return await _context.Translations
                .Where(t => t.UserId == userId)
                .OrderByDescending(t => t.CreatedAt)
                .Select(t => new TranslationResponseDto
                {
                    Id = t.Id,
                    OriginalText = t.OriginalText,
                    SourceLanguage = t.SourceLanguage,
                    TargetLanguage = t.TargetLanguage,
                    ChatGptTranslation = t.ChatGptTranslation,
                    GoogleTranslation = t.GoogleTranslation,
                    DeepLTranslation = t.DeepLTranslation,
                    MicrosoftTranslation = t.MicrosoftTranslation,
                    CreatedAt = t.CreatedAt
                })
                .ToListAsync();
        }

        public async Task<List<TranslationAdminResponseDto>> GetAllTranslationsForAdminAsync()
        {
            return await _context.Translations
                .Include(t => t.User)
                .OrderByDescending(t => t.CreatedAt)
                .Select(t => new TranslationAdminResponseDto
                {
                    Id = t.Id,
                    UserId = t.UserId,
                    UserEmail = t.User != null ? t.User.Email : "N/A",
                    OriginalText = t.OriginalText,
                    SourceLanguage = t.SourceLanguage,
                    TargetLanguage = t.TargetLanguage,
                    ChatGptTranslation = t.ChatGptTranslation,
                    GoogleTranslation = t.GoogleTranslation,
                    DeepLTranslation = t.DeepLTranslation,
                    MicrosoftTranslation = t.MicrosoftTranslation,
                    CreatedAt = t.CreatedAt
                })
                .ToListAsync();
        }

        public async Task DeleteTranslationAsync(int translationId, int userId)
        {
            var translation = await _context.Translations
                .Include(t => t.User)
                .FirstOrDefaultAsync(t => t.Id == translationId);

            if (translation == null)
                throw new ArgumentException("A fordítás nem található.");

            if (translation.UserId != userId)
                throw new UnauthorizedAccessException("Csak a saját fordításaidat törölheted.");

            _context.Translations.Remove(translation);
            await _context.SaveChangesAsync();
        }
    }
}