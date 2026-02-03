namespace Backend.DTOs.Evaluation
{
    public class TranslationEvaluationResponseDto
    {
        public int Id { get; set; }
        public string? TranslatorName { get; set; } = string.Empty;
        public int TranslationId { get; set; }
        public int? Rating { get; set; }
        public string? Comment { get; set; }
        public DateTime CreatedAt { get; set; }
        public string? OriginalText { get; set; }
        public string? TranslatedText { get; set; }
    }
}