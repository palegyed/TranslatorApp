using Backend.DTOs.User;

namespace Backend.Services
{
    public interface IUserStatisticsService
    {
        Task<UserFeedbackStatsDto> GetUserStatisticsAsync(int userId);
        Task<UserTranslationStatsDto> GetUserTranslationStatisticsAsync(int userId);
        Task<UserAnalysisStatsDto> GetUserAnalysisStatisticsAsync(int userId);
    }
}