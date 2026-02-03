namespace Backend.DTOs.User
{
    public class UserFeedbackStatsDto
    {
        public int TotalFeedbacks { get; set; }
        public int RatedTranslators { get; set; }
        public double AverageRating { get; set; }
        public DateTime? LastFeedbackAt { get; set; }
    }
}