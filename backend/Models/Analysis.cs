namespace Backend.Models
{
    public class Analysis
    {
        public int Id { get; set; }
        public int TranslationId { get; set; }
        public Translation? Translation { get; set; }
        public int SourceTranslatorId { get; set; }
        public Translator? SourceTranslator { get; set; }
        public int ReferenceTranslatorId { get; set; }
        public Translator? ReferenceTranslator { get; set; }
        public double? LengthRatio { get; set; }
        public double? WordRatio { get; set; }
        public double? BleuScore { get; set; }
        public double? SimilarityToOthers { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}