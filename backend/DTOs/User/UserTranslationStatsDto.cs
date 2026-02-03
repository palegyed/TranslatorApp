namespace Backend.DTOs.User
{
    public class UserTranslationStatsDto
    {
        public int TotalTranslations { get; set; }
        public double AverageCharacters { get; set; }
        public DateTime? LastTranslationAt { get; set; }
        public int ChatGptUses { get; set; }
        public int GoogleUses { get; set; }
        public int DeepLUses { get; set; }
        public int MicrosoftUses { get; set; }
        public string MostCommonSourceLanguage { get; set; } = "Nincs adat";
        public string MostCommonTargetLanguage { get; set; } = "Nincs adat";
    }
}