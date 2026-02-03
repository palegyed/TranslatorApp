using Backend.DTOs.Translation;
using Backend.Models;

namespace Backend.Services
{
    public interface ITranslationManagementService
    {
        Task<TranslationResponseDto> TranslateAndSaveAsync(int userId, TranslationRequest request);
        Task<List<TranslationResponseDto>> GetUserTranslationsAsync(int userId);
        Task<List<TranslationAdminResponseDto>> GetAllTranslationsForAdminAsync();
        Task DeleteTranslationAsync(int translationId, int userId);
    }
}