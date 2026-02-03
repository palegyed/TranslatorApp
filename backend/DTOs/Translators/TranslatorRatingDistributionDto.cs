namespace Backend.DTOs.Translators
{
    public class TranslatorRatingDistributionDto
    {
        public int TranslatorId { get; set; }
        public string TranslatorName { get; set; } = string.Empty;
        public Dictionary<int, int> Distribution { get; set; } = new();
        public double AverageRating { get; set; }
        public int Total { get; set; }
    }
}