namespace Backend.DTOs.Translation
{
    public class TranslationAdminResponseDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string UserEmail { get; set; } = string.Empty;
        public string OriginalText { get; set; } = string.Empty;
        public string SourceLanguage { get; set; } = string.Empty;
        public string TargetLanguage { get; set; } = string.Empty;
        public string? ChatGptTranslation { get; set; }
        public string? GoogleTranslation { get; set; }
        public string? DeepLTranslation { get; set; }
        public string? MicrosoftTranslation { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}