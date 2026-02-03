namespace Backend.DTOs.Analysis
{
    public class AnalyzeResult
    {
        public int TranslationId { get; set; }
        public string? SourceTranslatorName { get; set; } = string.Empty;
        public string? ReferenceTranslatorName { get; set; } = string.Empty;
        public double SimilarityToReference { get; set; }
        public double BleuScoreToReference { get; set; }
        public double LengthRatioToReference { get; set; }
        public double WordRatioToReference { get; set; }
        public DateTime CreatedAt { get; set; }
        public string? OriginalText { get; set; }
        public string? TranslatedText { get; set; }
    }
}