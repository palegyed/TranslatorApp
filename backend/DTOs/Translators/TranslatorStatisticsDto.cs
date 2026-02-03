namespace Backend.DTOs.Translators
{
    public class TranslatorStatisticsDto
    {
        public int TranslatorId { get; set; }
        public string TranslatorName { get; set; } = string.Empty;
        public double AverageRating { get; set; }
        public int TotalFeedbacks { get; set; }
        public DateTime? LastFeedbackDate { get; set; }
    }
}