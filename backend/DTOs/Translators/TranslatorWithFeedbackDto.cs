namespace Backend.DTOs.Translators
{
    public class TranslatorWithFeedbackDto
    {
        public int TranslatorId { get; set; }
        public string TranslatorName { get; set; } = string.Empty;
        public List<FeedbackWithUserDto> Feedbacks { get; set; } = new();
    }
}