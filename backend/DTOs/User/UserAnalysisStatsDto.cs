namespace Backend.DTOs.User
{
    public class UserAnalysisStatsDto
    {
        public int TotalAnalyses { get; set; }
        public double AverageCharacters { get; set; }
        public DateTime? LastAnalysisAt { get; set; }
        public List<ReferenceUsageStat> ReferenceUsage { get; set; } = new();
    }

    public class ReferenceUsageStat
    {
        public string TranslatorName { get; set; } = string.Empty;
        public int UsageCount { get; set; }
    }
}