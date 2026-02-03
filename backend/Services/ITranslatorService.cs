using Backend.DTOs.Translators;

namespace Backend.Services
{
    public interface ITranslatorService
    {
        Task<TranslatorWithFeedbackDto?> GetWithFeedbacksByIdAsync(int id);
        Task<IEnumerable<TranslatorStatisticsDto>> GetStatisticsAsync();
        Task<TranslatorRatingDistributionDto?> GetRatingDistributionByIdAsync(int id);
    }
}