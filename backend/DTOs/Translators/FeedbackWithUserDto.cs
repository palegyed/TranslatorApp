namespace Backend.DTOs.Translators
{
    public class FeedbackWithUserDto
    {
        public int FeedbackId { get; set; }
        public int Rating { get; set; }
        public string? Comment { get; set; }
        public DateTime CreatedAt { get; set; }
        public int UserId { get; set; }
        public string UserEmail { get; set; } = string.Empty;
    }
}