using Backend.DTOs.Analysis;

namespace Backend.Services
{
    public interface ITranslationAnalysisService
    {
        Task<IEnumerable<AnalyzeResult>> AnalyzeAsync(int userId, AnalyzeRequest request);
        Task<IEnumerable<AnalyzeResult>> GetUserAnalysesAsync(int userId);
        Task<IEnumerable<AnalyzeResultAdminDto>> GetAllAnalysesAsync();
        Task DeleteAnalysesByTranslationIdAsync(int translationId, string referenceTranslator, int userId);
    }
}