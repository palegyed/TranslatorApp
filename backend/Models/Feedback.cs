namespace Backend.Models
{
    public class Feedback
    {
        public int Id { get; set; }
        public int TranslationId { get; set; }
        public Translation? Translation { get; set; }
        public int? TranslatorId { get; set; }
        public Translator? Translator { get; set; }
        public int? Rating { get; set; }
        public string? Comment { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;  
    }
}