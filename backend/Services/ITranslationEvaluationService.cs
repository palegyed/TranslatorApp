using Backend.DTOs.Evaluation;

namespace Backend.Services
{
    public interface ITranslationEvaluationService
    {
        Task<TranslationEvaluationResponseDto> EvaluateTranslationAsync(int userId, TranslationEvaluationRequest request);
        Task<TranslationEvaluationResponseDto> UpdateEvaluationAsync(int evaluationId, int userId, UpdateEvaluationRequest request);
        Task DeleteEvaluationAsync(int evaluationId, int userId);
        Task<IEnumerable<TranslationEvaluationResponseDto>> GetUserEvaluationsAsync(int userId);
        Task<IEnumerable<TranslationEvaluationAdminResponseDto>> GetAllEvaluationsAsync();
    }
}