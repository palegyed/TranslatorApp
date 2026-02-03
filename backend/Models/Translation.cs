namespace Backend.Models
{
    public class Translation
    {
        public int Id { get; set; }
        public string OriginalText { get; set; } = string.Empty;
        public string SourceLanguage { get; set; } = string.Empty;
        public string TargetLanguage { get; set; } = string.Empty;
        public string ChatGptTranslation { get; set; } = string.Empty;
        public string GoogleTranslation { get; set; } = string.Empty;
        public string DeepLTranslation { get; set; } = string.Empty;
        public string MicrosoftTranslation { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public int UserId { get; set; }
        public User? User { get; set; }
    }
}