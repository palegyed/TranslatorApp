namespace Backend.DTOs.Evaluation
{
    public class TranslationEvaluationAdminResponseDto
    {
        public int EvaluationId { get; set; }
        public int TranslationId { get; set; }
        public int TranslatorId { get; set; }
        public string? TranslatorName { get; set; } = string.Empty;
        public string? SourceLanguage { get; set; }
        public string? TargetLanguage { get; set; }
        public string? OriginalText { get; set; }
        public string? TranslatedText { get; set; }
        public int? Rating { get; set; }
        public string? Comment { get; set; }
        public DateTime CreatedAt { get; set; }
        public int UserId { get; set; }
        public string? UserEmail { get; set; }
    }
}